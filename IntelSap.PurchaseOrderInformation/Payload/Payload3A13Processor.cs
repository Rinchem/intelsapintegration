using ChemStarCommon.Exceptions;
using ChemStarCommon.ExtensionMethods;
using ChemStarCoreApiHelper;
using ChemStarCoreApiHelper.Payloads.MovementOrders.v1;
using ChemStarEmailHelper;
using IntelSap.Common.Inbound;
using IntelSap.PurchaseOrderInformation._3A13.Models;
using Serilog;

namespace IntelSap.PurchaseOrderInformation.Payload;

public class Payload3A13Processor : IPayloadProcessor<PurchaseOrderInformationNotification>
{
    private readonly IMovementOrderController _movementController;
    private readonly IEmailController _emailController;

    public Payload3A13Processor(IMovementOrderController movementController, IEmailController emailController)
    {
        _movementController = movementController;
        _emailController = emailController;
    }

    public bool ProcessPayload(PurchaseOrderInformationNotification payload)
    {
        var movementOrders = BuildMovementOrders(payload);
        SubmitMovementOrders(movementOrders);
        return true;
    }

    private static List<MovementOrderV1> BuildMovementOrders(PurchaseOrderInformationNotification payload)
    {
        try
        {
            Log.Debug("Building movement orders.");
            return Pip3A13MovementOrderBuilder.BuildOrders(payload);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to build MovementOrder(s).", e);
        }
    }

    private void SubmitMovementOrders(List<MovementOrderV1> movementOrders)
    {
        try
        {
            Log.Debug($"Upserting {movementOrders.Count} orders.");
            movementOrders.ForEach(SubmitMovementOrder);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to submit MovementOrder(s).", e);
        }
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