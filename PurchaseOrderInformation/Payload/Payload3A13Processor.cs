using ChemStarCommon.Exceptions;
using ChemStarCoreApiHelper.EasyLinkImplementation;
using IntelSapCommon.Inbound;
using Microsoft.IdentityModel.Tokens;
using PurchaseOrderInformation.Domain;
using Serilog;

namespace PurchaseOrderInformation.Payload;

public class Payload3A13Processor : IPayloadProcessor<PurchaseOrderInformationEntity>
{
    private readonly EasyLinkMovementOrderController _movementController;

    public Payload3A13Processor(EasyLinkMovementOrderController movementController)
    {
        _movementController = movementController;
    }

    public bool ProcessPayload(PurchaseOrderInformationEntity payload)
    {
        try
        {
            var movementOrders = Pip3A13MovementOrderBuilder.BuildOrders(payload);

            Log.Debug("Upserting orders.");
            var responses = movementOrders.Select(
                order => _movementController.UpsertMovementOrderV1(order));

            var failedOrders = responses.Filter(r => r.IsSuccessful == false).ToArray();
            if (failedOrders.IsNullOrEmpty()) return true;
            var unsuccessfulOrderMessage = failedOrders.Aggregate("Orders that failed to build: ",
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