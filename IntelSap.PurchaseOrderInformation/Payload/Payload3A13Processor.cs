using ChemStarCommon.ExtensionMethods;
using ChemStarCoreApiHelper;
using ChemStarEmailHelper;
using IntelSap.Common.Inbound;
using IntelSap.Common.PurchaseOrderDatabase;
using IntelSap.Common.PurchaseOrderDatabase.Models;
using IntelSap.PurchaseOrderInformation._3A13.Builder;
using IntelSap.PurchaseOrderInformation._3A13.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IntelSap.PurchaseOrderInformation.Payload;

public class Payload3A13Processor : IPayloadProcessor<PurchaseOrderInformationNotification>
{
    private readonly IEmailController _emailController;
    private readonly PurchaseOrderDbContext _purchaseOrderDbContext;
    private readonly MovementOrderProcessor _movementOrderProcessor;

    public Payload3A13Processor(IMovementOrderController movementController, IEmailController emailController,
        PurchaseOrderDbContext purchaseOrderDbContext, MovementOrderProcessor movementOrderProcessor)
    {
        _emailController = emailController;
        _purchaseOrderDbContext = purchaseOrderDbContext;
        _movementOrderProcessor = movementOrderProcessor;
    }


    public bool ProcessPayload(PurchaseOrderInformationNotification payload)
    {
        var purchaseOrderNumber =
            payload.PurchaseOrderInformation.PurchaseOrderIdentifier.ProprietaryDocumentIdentifier;
        Log.Information($"Processing payload for purchase order {purchaseOrderNumber}");

        //Turn our payload into a list of simplified models
        var simplified3A13s = Simplified3A13Builder.Build(payload);
        //Pull existing PurchaseOrder data from our client only database
        var existingClientOnlyData = GetExistingClientOnlyData(purchaseOrderNumber);
        //Build and process the new orders
        var movementOrders = Pip3A13MovementOrderBuilder.BuildOrders(simplified3A13s, existingClientOnlyData);
        _movementOrderProcessor.ProcessMovementOrders(movementOrders);
        //Identify and cancel any old invalid orders
        var ordersToCancel = IdentifyExistingUnusedOrders(simplified3A13s, existingClientOnlyData);
        CancelExistingUnusedOrders(ordersToCancel);
        return true;
    }


    private Dictionary<UniqueOrderKey, PurchaseOrder> GetExistingClientOnlyData(string purchaseOrderNumber)
    {
        //Pull all client only data for the given purchase order number
        return _purchaseOrderDbContext.PurchaseOrderHeaders
            .Where(header => header.PurchaseOrderNumber == purchaseOrderNumber)
            .Include(header => header.LineItems)
            .ToDictionary(header => new UniqueOrderKey(header));
    }

    private static List<KeyValuePair<UniqueOrderKey, PurchaseOrder>> IdentifyExistingUnusedOrders(
        List<Simplified3A13> simplified3A13s, Dictionary<UniqueOrderKey, PurchaseOrder> existingClientOnlyData)
    {
        //Turn our simplified list into a dictionary so we can reference it more quickly
        var movementOrderDictionary = simplified3A13s
            .ToDictionary(simplified3A13 => new UniqueOrderKey(simplified3A13));

        //We want to cancel any orders that were previously active (i.e. in existingClientOnlyData)
        //but are not included on the most recent payload (i.e. not in simplified3A13s)
        var ordersToCancel = existingClientOnlyData
            .Where(headerEntry => !movementOrderDictionary.ContainsKey(headerEntry.Key) &&
                                  headerEntry.Value.Status != "Canceled")
            .ToList();
        return ordersToCancel;
    }

    private void CancelExistingUnusedOrders(List<KeyValuePair<UniqueOrderKey, PurchaseOrder>> ordersToCancel)
    {
        foreach (var orderToCancelEntry in ordersToCancel)
        {
            Log.Information($"Cancelling order {orderToCancelEntry.Key.Serialize()}");
            //TODO: Send cancellation request to EasyLink

            //Update the status of each order to "Canceled" in the client only database
            var orderToCancel = orderToCancelEntry.Value;
            orderToCancel.Status = "Canceled";
            orderToCancel.NumberOfTimesCancelled++;
        }

        _purchaseOrderDbContext.SaveChanges();
    }
}