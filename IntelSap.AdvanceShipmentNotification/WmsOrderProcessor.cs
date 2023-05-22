using ChemStarCommon.Exceptions;
using ChemStarWmsDataHelper.Models;
using IntelSap.AdvanceShipmentNotification._3B2;
using IntelSap.AdvanceShipmentNotification.Simple3B2Payload;
using IntelSap.AdvanceShipmentNotification.Wms;
using IntelSap.Common;
using IntelSap.Common.Outbound.Sender;
using IntelSap.Common.ReservationId;
using IntelSap.Common.ReservationId.Models;
using Serilog;

namespace IntelSap.AdvanceShipmentNotification;

public class WmsOrderProcessor
{
    private readonly IWmsOrdersAccessor _wmsDb;
    private readonly IReservationIdDb _reservationDb;
    private readonly IPipSender _pipSender;
    private readonly Simple3B2Builder _simple3B2Builder;
    private readonly bool _isFinal3B2;

    public WmsOrderProcessor(
        IWmsOrdersAccessor wmsDb,
        IReservationIdDb reservationDb,
        IPipSender pipSender,
        Simple3B2Builder simple3B2Builder,
        Configuration configuration
    )
    {
        _wmsDb = wmsDb;
        _reservationDb = reservationDb;
        _pipSender = pipSender;
        _simple3B2Builder = simple3B2Builder;
        _pipSender = pipSender;
        _isFinal3B2 = configuration.IsFinal3B2;
    }

    /// <summary>
    ///     Break order apart amongst line items and group them base on CostCode.
    ///     PIPs are then created based upon those groups within a Wms Order.
    /// </summary>
    /// <param name="orderName"></param>
    public void ProcessOrder(string orderName)
    {
        Log.Debug($"Processing Order {orderName}");

        var order = _wmsDb.PullOrderDetails(orderName);
        if (order == null) throw new ChemStarTechnicalException($"Couldn't find details for order {orderName}");

        if (!_isFinal3B2 && !HasOrderBeenFullyPicked(order))
        {
            Log.Information("Order has not been fully picked. Stop processing.");
            return;
        }

        if (order.PurchaseOrderNumber.StartsWith("300"))
        {
            Log.Information("Skipping order due to Purchase Order number beginning with 300.");
            return;
        }

        var simple3B2s = _simple3B2Builder.Build(_isFinal3B2, order, new ReservationIdStorage());
        Log.Information($"Built {simple3B2s.Count} simple 3B2s");
        foreach (var simple3B2 in simple3B2s) ProcessSimple3B2(simple3B2);
    }

    private bool HasOrderBeenFullyPicked(WmsOrderV1 order)
    {
        //If the order is closed assume it has been fully picked
        if (order.IsOpen == 0) return true;

        var requestedLineQuantity = order.Lines.Sum(line => line.RequestedQuantity);
        var transactionQuantity = order.InventoryTransactions.Sum(transaction => transaction.Quantity);

        //If the transaction picked quantity is greater or equal the requested quantity
        //assume the order has been fully picked
        return transactionQuantity >= requestedLineQuantity;
    }

    private void ProcessSimple3B2(Simple3B2 simple3B2)
    {
        var orderName = simple3B2.Info.ProprietaryReferenceId;
        var costCode = simple3B2.Info.CostCode;
        Log.Debug($"Processing OrderGroup {orderName} - {costCode}");

        // Create 3B2.
        var pipToBeSent = Pip3B2Builder.Build(_isFinal3B2, simple3B2);

        // Serialize pip into string for the RnifSender's service content.
        var serializedShipmentReceipt = PipConverter.SerializeIntoString(pipToBeSent);
        Log.Debug(serializedShipmentReceipt);

        // Send to Intel.
        _pipSender.Send(serializedShipmentReceipt);
    }
}