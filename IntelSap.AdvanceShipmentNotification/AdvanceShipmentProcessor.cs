using System.Text;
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
    private readonly bool _isFinal3B2;
    private readonly IReservationIdDb _reservationDb;
    private readonly int _wmsOrderLimit;
    private bool _didFailuresOccur;

    /// <param name="emailer">Used for handling email functionality with the EmailOptions section in AppSettings.</param>
    /// <param name="wmsDb">Used for handling the functionality in communicating with the WmsDbController.</param>
    /// <param name="activityBoardDb">Used for handling access to the SQLite database containing monitoring logs of program execution.</param>
    /// <param name="isFinal3B2">Boolean detailing whether this program is being run as an Initial or Final run of a 3B2 processing.</param>
    /// <param name="reservationDb">Used for handling access to the SQLite database containing access to the ReservationIdStorage table.</param>
    /// <param name="wmsOrderLimit"></param>
    public AdvanceShipmentProcessor(IEmailController emailer,
        IWmsOrdersAccessor wmsDb,
        IDbController activityBoardDb,
        bool isFinal3B2,
        IReservationIdDb reservationDb,
        int wmsOrderLimit)
    {
        _emailer = emailer;
        _wmsDb = wmsDb;
        _activityBoardDb = activityBoardDb;
        _isFinal3B2 = isFinal3B2;
        _reservationDb = reservationDb;
        _wmsOrderLimit = wmsOrderLimit;
    }

    /// <summary>
    /// Starts the flow of 3B2 handling.
    /// </summary>
    public void Start()
    {
        var which3B2 = Configuration.IsFinal3B2 ? "Goods Issued (Final)" : "Goods Picked (Initial)";
        Log.Information($"Beginning processing {which3B2} 3B2 Advance Shipment Notifications for open Quickshipper orders.");

        // Pull Quickshipper orders from WMS database.
        List<WmsOrderV1> ordersToBeShipped;
        try
        {
            ordersToBeShipped = _wmsDb.PullNewOrders(_wmsOrderLimit);
            Log.Debug($"Total orders found: {ordersToBeShipped.Count} out of order limit {_wmsOrderLimit}");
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
        foreach (var order in ordersToBeShipped)
        {
            try
            {
                ProcessOrder(order);
            }
            catch (Exception ex)
            {
                var msg = $"Order {order.Name} did not complete and was skipped due to " +
                          ex.Message + "\n" + ex.InnerException?.StackTrace;
                _didFailuresOccur = true;
                Log.Error(ex, msg);
                _emailer.SendExceptionEmail(ex, msg);
            }

            if (_isFinal3B2)
                _reservationDb.MarkOrderAsProcessed(order.Name, "Processed");
        }

        // Program finished, log final entry.
        var failureOccurenceMessage = _didFailuresOccur ? "3B2 run complete, with failures." : "Successful 3B2 run complete. No failures.";
        _activityBoardDb.CreateProgramStatusEntry(new ProgramStatus("Completed.", failureOccurenceMessage));
    }

    /// <summary>
    /// Break order apart amongst line items and group them base on CostCode.
    /// PIPs are then created based upon those groups within a Wms Order.
    /// </summary>
    /// <param name="order"></param>
    private void ProcessOrder(WmsOrderV1 order)
    {
        Log.Debug($"Processing Order {order.Name}");

        if (!_isFinal3B2)
        {
            // Check if initial order has been created.
            if (_reservationDb.FindMatchingRecord(order.Name).Any())
            {
                Log.Information($"Skipping order {order.Name} - already exists");
                return;
            }
        }
        else
        {
            // Check if this final order has already been processed.
            if (_reservationDb.HasOrderBeenProcessed(order.Name))
            {
                Log.Information($"Skipping order {order.Name} - already processed");
                return;
            }
        }

        // Group order line items/transactions based on cost code.
        var lineItemsByCostCode = order.InventoryTransactions.GroupBy(transaction => transaction.Lot); //Todo: change to costcode
        // Process each order line group.
        // foreach (var lineItemGroup in lineItemsByCostCode)
        // {
        //     // The cost code for this group.
        //     var groupCostCode = lineItemGroup.Key;
        //     // All the lines for this specific order and cost code.
        //     var groupedLines = lineItemGroup.ToList();
        //     ProcessOrderGroup(order, groupCostCode, groupedLines);
        // }

        ProcessOrderGroup(order, null, null);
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
        var pipToBeSent = Pip3B2Builder.Build(order, groupCostCode, groupedLines);

        if (_isFinal3B2)
            pipToBeSent.ThisDocumentIdentifier.ProprietaryDocumentIdentifier += reservationId; // TODO Add res# to PIP. Not sure this field is correct location.

        Log.Debug("Normal Service Content.");
        var serializedShipmentReceipt = PipConverter.SerializeIntoString(pipToBeSent);

        if (Configuration.ServiceContentOverride) 
        {
            Log.Debug("Overriding Service Content.");
            serializedShipmentReceipt = File.ReadAllText(Configuration.PathToOverrideFile, Encoding.UTF8);
        }

        // Send to Intel.
        IPipSender pipSender = new PipSender(Configuration.PipOptions, _activityBoardDb);
        pipSender.Send(serializedShipmentReceipt);
    }
}