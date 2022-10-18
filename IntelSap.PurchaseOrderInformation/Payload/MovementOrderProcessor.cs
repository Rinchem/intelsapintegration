using ChemStarCommon.Exceptions;
using ChemStarCommon.ExtensionMethods;
using ChemStarCoreApiHelper;
using ChemStarCoreApiHelper.Payloads.MovementOrders.v1;
using ChemStarEmailHelper;
using IntelSap.Common.PurchaseOrderDatabase;
using IntelSap.Common.PurchaseOrderDatabase.Models;
using Serilog;

namespace IntelSap.PurchaseOrderInformation.Payload;

public class MovementOrderProcessor
{
    private readonly IMovementOrderController _movementController;
    private readonly IEmailController _emailController;
    private readonly PurchaseOrderDbContext _purchaseOrderDbContext;

    public MovementOrderProcessor(IMovementOrderController movementController, IEmailController emailController,
        PurchaseOrderDbContext purchaseOrderDbContext)
    {
        _movementController = movementController;
        _emailController = emailController;
        _purchaseOrderDbContext = purchaseOrderDbContext;
    }

    public void ProcessMovementOrders(List<MovementOrderV1> movementOrders)
    {
        Log.Debug($"Upserting {movementOrders.Count} orders.");
        foreach (var order in movementOrders)
        {
            StoreClientOnlyData(order);
            SubmitMovementOrder(order);
        }
    }

    private void StoreClientOnlyData(MovementOrderV1 order)
    {
        var headerData = (PurchaseOrder?)order.ClientOnlyData ??
                         throw new ChemStarTechnicalException("ClientOnly header data was not set.");
        var lineData =
            order.Items?.Select(l =>
                (PurchaseOrderLineItem)l.ClientOnlyData ??
                throw new ChemStarTechnicalException("ClientOnly line data was not set.")) ??
            throw new ChemStarTechnicalException("No Items were set.");

        headerData.LineItems = lineData.ToList();

        //Only add header data if it doesn't already exist, otherwise entity tracking will apply the updates
        if (headerData.Id == 0) _purchaseOrderDbContext.PurchaseOrderHeaders.Add(headerData);
        else Log.Information($"Should be updating {headerData.Id}");
        _purchaseOrderDbContext.SaveChanges();
    }

    public void SubmitMovementOrder(MovementOrderV1 order)
    {
        try
        {
            Log.Debug($"Upserting order {order.ReferenceId}.");
            var result = _movementController.UpsertMovementOrderV1(order);
            Log.Debug($"Order {order.ReferenceId} received response {result.Serialize()}");
            if (!result.IsSuccessful)
                _emailController.SendDataSupportEmail(
                    $"Order {order.ReferenceId} received status {result.Status}.\n\nStatus:{result.Status}\nStatus Details:{result.StatusDetails}\nPayload:{order.SerializePretty()}",
                    $"Order {order.ReferenceId} Failed");
        }
        catch (Exception ex)
        {
            var message = $"Failed to submit order {order.ReferenceId}";
            Log.Error(ex, message);
            _emailController.TrySendExceptionEmail(ex, message, order.SerializePretty());
        }
    }
}