using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using ChemStarEmailHelper;
using IntelSap.AdvanceShipmentNotification.Wms;
using IntelSap.Common.ReservationId;
using Serilog;

namespace IntelSap.AdvanceShipmentNotification;

/// <summary>
/// Responsible for handling the overall flow of the program with regards to the 3B2 data.
/// </summary>
public class AdvanceShipmentProcessor
{
    private readonly IEmailController _emailer;
    private readonly IWmsOrdersAccessor _wmsDb;
    private readonly IDbController _activityBoardDb;
    private readonly IReservationIdDb _reservationDb;
    private readonly bool _isFinal3B2;
    private readonly int _wmsOrderLimit;
    private readonly int _wmsHoursToLookBack;
    private readonly WmsOrderProcessor _wmsOrderProcessor;

    /// <param name="emailer">Used for handling email functionality with the EmailOptions section in AppSettings.</param>
    /// <param name="wmsDb">Used for handling the functionality in communicating with the WmsDbController.</param>
    /// <param name="activityBoardDb">
    ///     Used for handling access to the SQLite database containing monitoring logs of program
    ///     execution.
    /// </param>
    /// <param name="configuration"></param>
    public AdvanceShipmentProcessor(
        IEmailController emailer,
        IWmsOrdersAccessor wmsDb,
        IDbController activityBoardDb,
        IReservationIdDb reservationDb,
        WmsOrderProcessor wmsOrderProcessor,
        Configuration configuration
    )
    {
        _emailer = emailer;
        _wmsDb = wmsDb;
        _activityBoardDb = activityBoardDb;
        _reservationDb = reservationDb;
        _wmsOrderProcessor = wmsOrderProcessor;
        _isFinal3B2 = configuration.IsFinal3B2;
        _wmsOrderLimit = configuration.WmsOrderLimit;
        _wmsHoursToLookBack = configuration.WmsLookBackInHours;
    }

    /// <summary>
    /// Starts the flow of 3B2 handling.
    /// </summary>
    public void Start()
    {
        var which3B2 = _isFinal3B2 ? "Goods Issued (Final)" : "Goods Picked (Initial)";
        Log.Information($"Beginning processing {which3B2} 3B2 Advance Shipment Notifications for WMS Outbound Orders.");

        // Pull Quickshipper orders from WMS database.
        var orderNamesToBeShipped = GetRelevantOrderNames();
        Log.Debug($"Total orders found: {orderNamesToBeShipped.Count} out of order limit {_wmsOrderLimit}");

        var failureCount = 0;
        foreach (var orderName in orderNamesToBeShipped)
            // Don't end program if one order fails, continue on to the next.
            try
            {
                ProcessAndRecordOrder(orderName);
            }
            catch (Exception ex)
            {
                var msg = $"Order {orderName} failed to process";
                failureCount++;
                Log.Error(ex, msg);
                _emailer.TrySendExceptionEmail(ex, msg);
            }

        // Program finished, log final entry.
        var statusMessage = failureCount > 0
            ? $"Unsuccessful 3B2 run complete. {failureCount} failures."
            : "Successful 3B2 run complete. No failures.";
        _activityBoardDb.CreateProgramStatusEntry(new ProgramStatus("Completed.", statusMessage));
    }

    public void ProcessAndRecordOrder(string orderName)
    {
        // Skip any orders that shouldn't be processed
        if (!ShouldOrderBeProcessed(orderName)) return;

        //Process the order
        _wmsOrderProcessor.ProcessOrder(orderName);

        //Mark the order as processed
        if (_isFinal3B2)
            _reservationDb.MarkOrderAsProcessed(orderName, "Processed");
    }

    private HashSet<string> GetRelevantOrderNames()
    {
        try
        {
            return _wmsDb.PullNewOrderNames(_wmsOrderLimit, _wmsHoursToLookBack);
        }
        catch (Exception e)
        {
            const string msg = "Failure to return Outbound Orders from WMS.";
            Log.Error(e, msg);
            _emailer.TrySendExceptionEmail(e, msg);
            _activityBoardDb.CreateProgramStatusEntry(new ProgramStatus("Failed", msg + " " + e.Message));
            return new HashSet<string>();
        }
    }

    private bool ShouldOrderBeProcessed(string orderName)
    {
        string? doNotProcessMessage = null;

        //Pull matching records for the reservation db
        var matchingRecords = _reservationDb.FindMatchingRecords(orderName);
        if (!_isFinal3B2)
        {
            // Check if initial order has been created.
            if (matchingRecords.Any())
                doNotProcessMessage = "Pick 3B2 already sent";
        }
        else
        {
            // Check if we have sent the initial 3B2.
            if (!matchingRecords.Any())
                doNotProcessMessage = "Pick 3B2 has not been sent yet";
            // Check if this final order has already been picked and has received all reservationNumbers from Intel.
            else if (matchingRecords.Any(record => string.IsNullOrEmpty(record.ReservationNumber)))
                doNotProcessMessage = "Intel reservation number(s) have not been received yet";
            //Check if the order has already been processed
            else if (matchingRecords.Any(record => record.OrderStatus == "Processed"))
                doNotProcessMessage = "Ship 3B2 already sent";
        }

        if (doNotProcessMessage == null) return true;

        Log.Information($"Skipping order {orderName} - {doNotProcessMessage}");
        return false;
    }
}