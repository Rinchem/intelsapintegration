using System.Text;
using ChemStarCommon.Exceptions;
using ChemStarCommon.ExtensionMethods;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common;
using IntelSap.Common.Outbound.Sender;
using IntelSap.Common.PurchaseOrderDatabase;
using IntelSap.Common.PurchaseOrderDatabase.Models;
using IntelSap.PurchaseOrderConfirmation._4B2.Builders;
using IntelSap.PurchaseOrderConfirmation.WmsDataAccess;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog;

namespace IntelSap.PurchaseOrderConfirmation;

public class WmsOrderProcessor
{
    private readonly IPipSender _pipSender;
    private readonly IWmsOrdersAccessor _wmsOrdersAccessor;
    private readonly PurchaseOrderDbContext _purchaseOrderContext;

    public WmsOrderProcessor(
        IPipSender pipSender,
        IWmsOrdersAccessor wmsOrdersAccessor,
        PurchaseOrderDbContext purchaseOrderContext
    )
    {
        _pipSender = pipSender;
        _wmsOrdersAccessor = wmsOrdersAccessor;
        _purchaseOrderContext = purchaseOrderContext;
    }

    /// <summary>
    ///     Takes in a WmsOrderV1 and then builds and sends out any relevant 4B2 PIP documents to Intel
    /// </summary>
    /// <param name="order"></param>
    public void ProcessOrder(string orderName)
    {
        Log.Information($"Processing order {orderName}");

        //Pull our order details if we can find any
        var order = _wmsOrdersAccessor.PullOrderDetails(orderName);
        if (order == null) throw new ChemStarTechnicalException($"Couldn't find details for order {orderName}");
        Log.Debug(order.Serialize(Formatting.Indented));

        //Get existing purchase order from the client only DB
        Log.Information($"Getting existing purchase order for order {order.Name}");
        var purchaseOrder = GetRelevantPurchaseOrder(order);

        if (!ShouldOrderBeProcessed(purchaseOrder, order)) return;

        //Create 4B2s based on the order
        var pip4B2List = Pip4B2Builder.Build(order, purchaseOrder!);
        Log.Information($"Created {pip4B2List.Count} PIPs for order {order.Name}");

        pip4B2List.ForEach(pip4B2 =>
        {
            var serialized4B2 = PipConverter.SerializeIntoString(pip4B2);
            if (Configuration.ServiceContentOverride)
            {
                Log.Information("Overriding service content.");
                serialized4B2 = File.ReadAllText(Configuration.PathToOverrideFile, Encoding.UTF8);
            }

            Log.Debug(serialized4B2);
            _pipSender.Send(serialized4B2);
        });

        //Update the database so we don't process this order again
        MarkOrderAsProcessed(purchaseOrder!);
    }

    private PurchaseOrder? GetRelevantPurchaseOrder(WmsOrderV1 order)
    {
        var purchaseOrderNumber = order.PurchaseOrderNumber;
        var desiredDeliveryDate = order.RequestedDeliverDate?.ToString("yyyy-MM-dd") ?? "";
        var relevantPurchaseOrders = _purchaseOrderContext.PurchaseOrderHeaders
            .Where(poHeader =>
                poHeader.PurchaseOrderNumber == purchaseOrderNumber &&
                poHeader.DesiredDeliveryDate == desiredDeliveryDate
            )
            .Include(poHeader => poHeader.LineItems)
            .ToList();
        if (relevantPurchaseOrders.Count == 0) return null;
        if (relevantPurchaseOrders.Count == 1) return relevantPurchaseOrders.First();

        throw new ChemStarTechnicalException(
            $"More than one relevant PurchaseOrder was found for order {order.Name}. This shouldn't be possible.");
    }

    private bool ShouldOrderBeProcessed(PurchaseOrder? purchaseOrder, WmsOrderV1 order)
    {
        //Only process orders that have come through the integration
        var isOrderAnIntegrationOrder = purchaseOrder != null;
        if (!isOrderAnIntegrationOrder)
        {
            Log.Information($"Skipping order {order.Name} - not an integration order");
            return false;
        }

        //Don't process the same order more than once
        var hasOrderAlreadyBeenProcessed = purchaseOrder!.HasShipConfirmationBeenSent;
        if (hasOrderAlreadyBeenProcessed)
        {
            Log.Information($"Skipping order {order.Name} - already processed");
            return false;
        }

        return true;
    }

    private void MarkOrderAsProcessed(PurchaseOrder purchaseOrder)
    {
        purchaseOrder.HasShipConfirmationBeenSent = true;
        _purchaseOrderContext.SaveChanges();
    }
}