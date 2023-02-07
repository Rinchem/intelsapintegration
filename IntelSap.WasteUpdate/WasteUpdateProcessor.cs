using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using IntelSap.Common.Inbound;
using IntelSap.WasteUpdate.DataAccessor;
using IntelSap.WasteUpdate.Disposition;
using IntelSap.WasteUpdate.Domain;
using IntelSap.WasteUpdate.Notifications;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace IntelSap.WasteUpdate;

public class WasteUpdateProcessor : IPayloadProcessor<WasteUpdateEntity>
{
    private readonly WmsInventoryAccessor _wmsAccessor;
    private readonly DispositionService _dispositionService;
    private readonly IEmailController _emailer;

    public WasteUpdateProcessor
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
    /// Updates the inventory status of the payload items to scrap and notifies
    /// warehouses of this change. If the quantity specified from the requester
    /// does not match our records or any requested items aren't found in the
    /// database, the requester will be notified of the discrepancies. In
    /// either case the disposition request will still be sent. If
    /// the WasteType code of the requested payload is not "501" the payload
    /// will not be processed.
    /// </summary>
    /// <param name="payload">Inventory items to be marked as waste.</param>
    /// <returns>The WasteType code from the WasteUpdate payload.</returns>
    public string ProcessPayload(WasteUpdateEntity payload)
    {
        Log.Debug("Processing waste update data.");

        // Ignore non-"551" waste type requests
        if (payload.WasteType != "551")
        {
            Log.Warning(
                "This service only expects to handle inventory scrap adjustments of type 551. " +
                $"Type ${payload.WasteType} was received.");
            return payload.WasteType;
        }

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

        _emailer.SendHoldCodeUpdateEmail(flatRequestedInventory);
        _emailer.SendQuantityMismatchEmail(requestedInventory);

        if (scrapResults.Any(i => !i.Response.IsSuccessful))
            throw new ChemStarTechnicalException("Disposition request unsuccessful.");

        return payload.WasteType;
    }
}