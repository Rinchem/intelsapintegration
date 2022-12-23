using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using IntelSap.Common.Inbound;
using IntelSap.WasteUpdate.DataAccessor;
using IntelSap.WasteUpdate.Domain;
using Serilog;
using static IntelSap.WasteUpdate.DataAccessor.WmsInventoryAccessor;

namespace IntelSap.WasteUpdate.Payload;

public class Payload4C1Processor : IPayloadProcessor<WasteUpdateEntity>
{
    private readonly WmsInventoryAccessor _wmsAccessor;
    private readonly WasteService _wasteService;
    private readonly IEmailController _emailer;

    public Payload4C1Processor
    (
        WmsInventoryAccessor wmsAccessor,
        WasteService wasteService,
        IEmailController emailer
    )
    {
        _wmsAccessor = wmsAccessor;
        _wasteService = wasteService;
        _emailer = emailer;
    }

    /// <summary>
    /// Updates the inventory status of the payload items and notifies
    /// warehouses of this change. If the quantity specified from the requester
    /// does not match our records, an email is also sent notifying the
    /// requester of the discrepancy. In this case the inventory will still be
    /// updated.
    /// </summary>
    /// <param name="payload">Inventory items to be marked as waste.</param>
    /// <returns>
    /// False if a quantity mismatch email was sent, true otherwise.
    /// </returns>
    /// <exception cref="ChemStarTechnicalException"></exception>
    public bool ProcessPayload(WasteUpdateEntity payload)
    {
        Log.Debug("Processing waste update data.");

        var requestedInventory = _wmsAccessor.GetRequestedInventory(payload);

        // TODO: Send email for unmatched items, filter those out of requestedInventory

        var updateSuccessful = _wasteService.UpdateWaste(
            requestedInventory.Select(i => i.MatchingInventoryItems).ToList());
        if (!updateSuccessful)
            throw new ChemStarTechnicalException("Waste update request unsuccessful.");

        // TODO: Flatten WmsInventoryV1 values in requestedInventory

        HoldCodeNotification.SendEmail(_emailer, requestedInventory);

        return !SendMismatchedQuantityEmail(requestedInventory);
    }

    private bool SendMismatchedQuantityEmail
    (
        IEnumerable<WasteUpdateRequestAndMatchingInventory> requestedInventory
    )
    {
        var mismatchedQuantityItems = requestedInventory
            .Filter(i => i.RequestQuantity != i.MatchingWmsQuantity)
            .ToList();
        if (!mismatchedQuantityItems.Any()) return false;

        var message =
            "The requested quantity for the following items did not match our data:\n" +
            "([Lot / ProductId]: Requested Quantity | Actual Quantity)" +
            mismatchedQuantityItems.Aggregate("", (message, item) =>
                message +
                $"\n[{item.RequestWasteItem.ProprietaryLotId} " +
                $"/ {item.RequestWasteItem.ProprietaryProductId}]: " +
                $"{item.RequestQuantity} | {item.MatchingWmsQuantity}");
        return _emailer.TrySendDataSupportEmail(message);
    }
}