using System.Text;
using ChemStarCommon.Exceptions;
using ChemStarCommon.ExtensionMethods;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common;
using IntelSap.Common.Outbound.Sender;
using IntelSap.Common.PurchaseOrderDatabase;
using IntelSap.Common.PurchaseOrderDatabase.Models;
using IntelSap.PurchaseOrderConfirmation._4B2.Builders;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog;

namespace IntelSap.PurchaseOrderConfirmation;

public class WmsOrderProcessor
{
    private readonly IPipSender _pipSender;
    private readonly PurchaseOrderDbContext _purchaseOrderContext;

    public WmsOrderProcessor(
        IPipSender pipSender,
        PurchaseOrderDbContext purchaseOrderContext
    )
    {
        _pipSender = pipSender;
        _purchaseOrderContext = purchaseOrderContext;
    }

    /// <summary>
    ///     Takes in a WmsOrderV1 and then builds and sends out any relevant 4B2 PIP documents to Intel
    /// </summary>
    /// <param name="order"></param>
    public void ProcessOrder(WmsOrderV1 order)
    {
        Log.Information($"Processing order {order.Name}");
        Log.Debug(order.Serialize(Formatting.Indented));

        //Get existing purchase order from the client only DB
        Log.Information($"Getting existing purchase order for order {order.Name}");
        var purchaseOrder = GetRelevantPurchaseOrder(order);

        //Check if we should be processing this order
        if (!IsOrderAnIntegrationOrder(purchaseOrder))
        {
            Log.Information($"Skipping order {order.Name} - not an integration order");
            return;
        }

        //Check if this order has already been processed
        if (HasOrderBeenProcessed(purchaseOrder!))
        {
            Log.Information($"Skipping order {order.Name} - already processed");
            return;
        }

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
        MarkOrderAsProcessed(order, purchaseOrder!);
    }

    private bool IsOrderAnIntegrationOrder(PurchaseOrder? purchaseOrder) =>
        purchaseOrder != null;

    private bool HasOrderBeenProcessed(PurchaseOrder purchaseOrder) =>
        purchaseOrder.HasShipConfirmationBeenSent;

    private PurchaseOrder? GetRelevantPurchaseOrder(WmsOrderV1 order)
    {
        var purchaseOrderNumber = order.PurchaseOrderNumber;
        var desiredDeliveryDate = order.RequestedShipDate?.ToString("yyyy-MM-dd") ?? "";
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

    private void MarkOrderAsProcessed(WmsOrderV1 order, PurchaseOrder purchaseOrder)
    {
        purchaseOrder.HasShipConfirmationBeenSent = true;
        _purchaseOrderContext.SaveChanges();
    }
}