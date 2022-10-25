using System.Text;
using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using ChemStarEmailHelper;
using ChemStarWmsDataHelper.Models;
using IntelSap.AdvanceShipmentNotification._3B2;
using IntelSap.AdvanceShipmentNotification.Wms;
using IntelSap.Common;
using IntelSap.Common.Outbound.Sender;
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
    private readonly IPipSender _pipSender;
    private readonly bool _isFinal3B2;
    private readonly int _wmsOrderLimit;
    private readonly int _wmsHoursToLookBack;
    private bool _didFailuresOccur;
    private readonly bool _serviceContentOverride;
    private readonly string _pathToOverrideFile;

    /// <param name="emailer">Used for handling email functionality with the EmailOptions section in AppSettings.</param>
    /// <param name="wmsDb">Used for handling the functionality in communicating with the WmsDbController.</param>
    /// <param name="activityBoardDb">
    ///     Used for handling access to the SQLite database containing monitoring logs of program
    ///     execution.
    /// </param>
    /// <param name="reservationDb">
    ///     Used for handling access to the SQLite database containing access to the
    ///     ReservationIdStorage table.
    /// </param>
    /// <param name="pipSender"></param>
    /// <param name="configuration"></param>
    public AdvanceShipmentProcessor(IEmailController emailer,
        IWmsOrdersAccessor wmsDb,
        IDbController activityBoardDb,
        IReservationIdDb reservationDb,
        IPipSender pipSender,
        Configuration configuration
    )
    {
        _emailer = emailer;
        _wmsDb = wmsDb;
        _activityBoardDb = activityBoardDb;
        _reservationDb = reservationDb;
        _pipSender = pipSender;
        _isFinal3B2 = configuration.IsFinal3B2;
        _wmsOrderLimit = configuration.WmsOrderLimit;
        _wmsHoursToLookBack = configuration.WmsLookBackInHours;
        _serviceContentOverride = configuration.ServiceContentOverride;
        _pathToOverrideFile = configuration.PathToOverrideFile;
    }

    /// <summary>
    /// Starts the flow of 3B2 handling.
    /// </summary>
    public void Start()
    {
        var which3B2 = _isFinal3B2 ? "Goods Issued (Final)" : "Goods Picked (Initial)";
        Log.Information($"Beginning processing {which3B2} 3B2 Advance Shipment Notifications for open Quickshipper orders.");

        // Pull Quickshipper orders from WMS database.
        HashSet<string> orderNamesToBeShipped;
        try
        {
            orderNamesToBeShipped = _wmsDb.PullNewOrderNames(_wmsOrderLimit, _wmsHoursToLookBack);
            Log.Debug($"Total orders found: {orderNamesToBeShipped.Count} out of order limit {_wmsOrderLimit}");
        }
        catch (Exception e)
        {
            const string msg = "Failure to return Quickshipper orders from WMS.";
            Log.Error(e, msg);
            _emailer.SendExceptionEmail(e, msg);
            _activityBoardDb.CreateProgramStatusEntry(new ProgramStatus("Failed", msg + " " + e.Message));
            return;
        }

        // Don't end program if one order fails, continue on to the next.
        foreach (var orderName in orderNamesToBeShipped)
        {
            try
            {
                ProcessOrder(orderName);
            }
            catch (Exception ex)
            {
                var msg = $"Order {orderName} did not complete and was skipped due to " +
                          ex.Message + "\n" + ex.InnerException?.StackTrace;
                _didFailuresOccur = true;
                Log.Error(ex, msg);
                _emailer.SendExceptionEmail(ex, msg);
            }

            if (_isFinal3B2)
                _reservationDb.MarkOrderAsProcessed(orderName, "Processed");
        }

        // Program finished, log final entry.
        var failureOccurenceMessage = _didFailuresOccur ? "3B2 run complete, with failures." : "Successful 3B2 run complete. No failures.";
        _activityBoardDb.CreateProgramStatusEntry(new ProgramStatus("Completed.", failureOccurenceMessage));
    }

    /// <summary>
    ///     Break order apart amongst line items and group them base on CostCode.
    ///     PIPs are then created based upon those groups within a Wms Order.
    /// </summary>
    /// <param name="orderName"></param>
    private void ProcessOrder(string orderName)
    {
        Log.Debug($"Processing Order {orderName}");
        // Filter orders that have already been processed
        if (!_isFinal3B2)
        {
            // Check if initial order has been created.
            if (_reservationDb.FindMatchingRecord(orderName).Any())
            {
                Log.Information($"Skipping order {orderName} - already exists");
                return;
            }
        }
        else
        {
            // Check if this final order has already been processed.
            if (_reservationDb.HasOrderBeenProcessed(orderName))
            {
                Log.Information($"Skipping order {orderName} - already processed");
                return;
            }
        }


        var order = _wmsDb.PullOrderDetails(orderName);
        if (order == null) throw new ChemStarTechnicalException($"Couldn't find details for order {orderName}");

        // Group order line items/transactions based on cost code.
        var lineItemsByCostCode = order.InventoryTransactions.GroupBy(transaction => transaction.Lot); //Todo: change to costcode
        // Process each order line group.
        foreach (var lineItemGroup in lineItemsByCostCode)
        {
            // The cost code for this group.
            var groupCostCode = lineItemGroup.Key;
            // All the lines for this specific order and cost code.
            var groupedLines = lineItemGroup.ToList();
            ProcessOrderGroup(order, groupCostCode, groupedLines);
        }
    }

    private void ProcessOrderGroup(WmsOrderV1 order, string? groupCostCode, List<WmsOrderInventoryTransactionV1>? groupedLines)
    {
        Log.Debug($"Processing OrderGroup {groupCostCode}");

        // Initial 3B2 stores OrderInfo.
        var reservationId = "";
        if (!_isFinal3B2)
        {
            Log.Debug($"Storing Order {order.Name} and " +
                      $"GroupCostCode: {groupCostCode} into ReservationId database.");
            _reservationDb.StoreOrderInfo(order.Name, groupCostCode);
        }
        else
        {
            // Final 3B2 assigns ReservationId
            reservationId = _reservationDb.RetrieveReservationId(order.Name);
            Log.Debug($"Retrieved ReservationId {reservationId} from database for Order {order.Name}.");
        }

        // Create 3B2.
        var pipToBeSent = Pip3B2Builder.Build(_isFinal3B2, order, groupCostCode, groupedLines);

        if (_isFinal3B2)
            pipToBeSent.ThisDocumentIdentifier.ProprietaryDocumentIdentifier += reservationId; // TODO Add res# to PIP. Not sure this field is correct location.

        Log.Debug("Normal Service Content.");
        var serializedShipmentReceipt = PipConverter.SerializeIntoString(pipToBeSent);

        if (_serviceContentOverride)
        {
            Log.Debug("Overriding Service Content.");
            serializedShipmentReceipt = File.ReadAllText(_pathToOverrideFile, Encoding.UTF8);
        }

        Log.Debug(serializedShipmentReceipt);

        // Send to Intel.
        _pipSender.Send(serializedShipmentReceipt);
    }
}