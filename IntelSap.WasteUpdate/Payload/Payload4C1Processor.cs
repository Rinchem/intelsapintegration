using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using IntelSap.Common.Inbound;
using IntelSap.WasteUpdate.DataAccessor;
using IntelSap.WasteUpdate.Disposition;
using IntelSap.WasteUpdate.Domain;
using IntelSap.WasteUpdate.Notifications;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace IntelSap.WasteUpdate.Payload;

public class Payload4C1Processor : IPayloadProcessor<WasteUpdateEntity>
{
    private readonly WmsInventoryAccessor _wmsAccessor;
    private readonly DispositionService _dispositionService;
    private readonly IEmailController _emailer;

    public Payload4C1Processor
    (
        WmsInventoryAccessor wmsAccessor,
        DispositionService dispositionService,
        IEmailController emailer
    )
    {
        _wmsAccessor = wmsAccessor;
        _dispositionService = dispositionService;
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
    /// True if all disposition requests were successful, false otherwise.
    /// False if a quantity mismatch email was sent, true otherwise.
    /// </returns>
    public void ProcessPayload(WasteUpdateEntity payload)
    {
        Log.Debug("Processing waste update data.");

        var requestedInventory = _wmsAccessor.GetRequestedInventory(payload);

        // Notify requester about any unmatched inventory items and remove them from the list.
        var unmatchedInventory = requestedInventory
            .Filter(i => i.MatchingInventoryItems.IsNullOrEmpty())
            .ToList();
        if (unmatchedInventory.Any())
        {
            _emailer.SendUnmatchedInventoryEmail(unmatchedInventory);
            requestedInventory = requestedInventory
                .Filter(i => !i.MatchingInventoryItems.IsNullOrEmpty())
                .ToList();
        }

        var flatRequestedInventory = requestedInventory
            .SelectMany(i => i.MatchingInventoryItems)
            .ToList();

        var scrapResults = _dispositionService.SendDisposition(flatRequestedInventory);

        // TODO: Flatten WmsInventoryV1 values in requestedInventory

        _emailer.SendHoldCodeUpdateEmail(requestedInventory);
        _emailer.SendQuantityMismatchEmail(requestedInventory);

        if (scrapResults.Any(i => !i.Response.IsSuccessful))
            throw new ChemStarTechnicalException("Disposition request unsuccessful.");
    }
}