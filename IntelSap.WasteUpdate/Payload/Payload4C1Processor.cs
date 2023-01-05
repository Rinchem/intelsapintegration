using ChemStarEmailHelper;
using IntelSap.Common.Inbound;
using IntelSap.WasteUpdate.DataAccessor;
using IntelSap.WasteUpdate.Domain;
using Microsoft.IdentityModel.Tokens;
using Serilog;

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
    public bool ProcessPayload(WasteUpdateEntity payload)
    {
        Log.Debug("Processing waste update data.");

        var requestedInventory = _wmsAccessor.GetRequestedInventory(payload);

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

        var scrapResponse = _wasteService.UpdateWaste(
            requestedInventory
                .Select(i => i.MatchingInventoryItems)
                .ToList());

        // TODO: Flatten WmsInventoryV1 values in requestedInventory

        _emailer.SendHoldCodeUpdateEmail(requestedInventory);
        _emailer.SendQuantityMismatchEmail(requestedInventory);

        return scrapResponse.IsSuccessful;
    }
}