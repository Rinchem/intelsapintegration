using ChemStarCommon.Exceptions;
using ChemStarCoreApiHelper.EasyLinkImplementation;
using IntelSap.Common.Inbound;
using IntelSap.PurchaseOrderInformation.Domain;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace IntelSap.PurchaseOrderInformation.Payload;

public class Payload3A13Processor : IPayloadProcessor<PurchaseOrderEntity>
{
    private readonly EasyLinkMovementOrderController _movementController;

    public Payload3A13Processor(EasyLinkMovementOrderController movementController)
    {
        _movementController = movementController;
    }

    public bool ProcessPayload(PurchaseOrderEntity payload)
    {
        try
        {
            var movementOrders = Pip3A13MovementOrderBuilder.BuildOrders(payload);

            Log.Debug("Upserting orders.");
            var responses = movementOrders.Select(
                order => _movementController.UpsertMovementOrderV1(order));

            var failedOrders = responses.Filter(r => r.IsSuccessful == false).ToArray();
            if (failedOrders.IsNullOrEmpty()) return true;
            var unsuccessfulOrderMessage = failedOrders.Aggregate("Failed orders:",
                (current, failedOrder)
                    => current + $"\nID: {failedOrder.MovementOrderId};"
                               + $"Status: {failedOrder.Status};"
                               + $"Details: {failedOrder.StatusDetails}");
            throw new ChemStarTechnicalException(unsuccessfulOrderMessage);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to build and send MovementOrder(s).", e);
        }
    }
}