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
    private bool _didFailuresOccur;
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
        Log.Information($"Beginning processing {which3B2} 3B2 Advance Shipment Notifications for open Quickshipper orders.");

        // Pull Quickshipper orders from WMS database.
        var orderNamesToBeShipped = GetRelevantOrderNames();
        Log.Debug($"Total orders found: {orderNamesToBeShipped.Count} out of order limit {_wmsOrderLimit}");

        foreach (var orderName in orderNamesToBeShipped)
            // Don't end program if one order fails, continue on to the next.
            try
            {
                // Skip any orders that have already been processed
                if (HasOrderAlreadyBeenProcessed(orderName)) continue;

                //Process the order
                _wmsOrderProcessor.ProcessOrder(orderName);

                //Mark the order as processed
                if (_isFinal3B2)
                    _reservationDb.MarkOrderAsProcessed(orderName, "Processed");
            }
            catch (Exception ex)
            {
                var msg = $"Order {orderName} did not complete and was skipped due to " +
                          ex.Message + "\n" + ex.InnerException?.StackTrace;
                _didFailuresOccur = true;
                Log.Error(ex, msg);
                _emailer.SendExceptionEmail(ex, msg);
            }

        // Program finished, log final entry.
        var failureOccurenceMessage = _didFailuresOccur ? "3B2 run complete, with failures." : "Successful 3B2 run complete. No failures.";
        _activityBoardDb.CreateProgramStatusEntry(new ProgramStatus("Completed.", failureOccurenceMessage));
    }

    private HashSet<string> GetRelevantOrderNames()
    {
        try
        {
            return _wmsDb.PullNewOrderNames(_wmsOrderLimit, _wmsHoursToLookBack);
        }
        catch (Exception e)
        {
            const string msg = "Failure to return Quickshipper orders from WMS.";
            Log.Error(e, msg);
            _emailer.SendExceptionEmail(e, msg);
            _activityBoardDb.CreateProgramStatusEntry(new ProgramStatus("Failed", msg + " " + e.Message));
            return new HashSet<string>();
        }
    }

    private bool HasOrderAlreadyBeenProcessed(string orderName)
    {
        if (!_isFinal3B2)
        {
            // Check if initial order has been created.
            if (_reservationDb.FindMatchingRecords(orderName).Any())
            {
                Log.Information($"Skipping order {orderName} - already exists");
                return true;
            }
        }
        else
        {
            // Check if this final order has already been processed.
            if (_reservationDb.HasOrderBeenProcessed(orderName))
            {
                Log.Information($"Skipping order {orderName} - already processed");
                return true;
            }
        }

        return false;
    }
}