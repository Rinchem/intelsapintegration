using ChemStarEmailHelper;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common.Inbound;
using IntelSap.WasteUpdate.DataAccessor;
using IntelSap.WasteUpdate.Domain;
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
        IEmailController emailer,
        WasteService wasteService
    )
    {
        _wmsAccessor = wmsAccessor;
        _wasteService = wasteService;
        _emailer = emailer;
    }

    public bool ProcessPayload(WasteUpdateEntity payload)
    {
        Log.Debug("Processing waste update data.");
        var requestedInventory = _wmsAccessor.GetRequestedInventory(payload);
        var response = _wasteService.UpdateWaste(
            requestedInventory.Select(i => i.wmsItems).ToList());
        SendWasteUpdateEmails(requestedInventory);
        return HandleResponse(response);
    }

    private bool HandleResponse(string response)
    {
        // TODO: (Handle response appropriately)
        throw new NotImplementedException();
    }

    private (bool statusEmailSent, bool quantityEmailSent) SendWasteUpdateEmails
    (
        List<(List<WmsInventoryV1> wmsItems, WmsInventoryAccessor.OriginalData original)>
            requestedInventory
    )
    {
        // TODO: Logic to send waste update email
        if (!requestedInventory.Any()) return (false, false);

        // Should this just be passed the query, or the results as well?

        // Email Rinchem (warehouse) operations notifying of necessary scrap
        // If total quantity doesn't match 4C1 to WMS send an email noting quantities don't match

        // OLD CODE
        // var updateResults = _wmsAccessor.UpdateWaste(payload);
        // if (updateResults.Any()) SendWasteUpdateEmail(updateResults.Select(r => r.item).ToList());

        // else return false;

        var mismatchedQuantityEmailSent = TrySendMismatchedQuantityEmail(
            requestedInventory.Select(i => i.original));

        return (false, mismatchedQuantityEmailSent);
    }

    private bool TrySendMismatchedQuantityEmail
    (
        IEnumerable<WmsInventoryAccessor.OriginalData> originals
    )
    {
        var mismatchedQuantityItems = originals.Filter(
                i => i.Quantities.WmsQuantity != i.Quantities.RequestQuantity)
            .ToList();
        if (!mismatchedQuantityItems.Any()) return false;

        var mismatchedQuantityMessage = mismatchedQuantityItems.Select(i =>
            $"\n{i.Lot}/{i.ProductId}: {i.Quantities.RequestQuantity} | {i.Quantities.WmsQuantity}");

        return _emailer.TrySendDataSupportEmail(
            "The requested quantity for the following items did not match our data.\n" +
            "The status of our inventory for these items will still be updated.\n\n" +
            "[Lot/ProductId]: Requested Quantity | Actual Quantity" +
            mismatchedQuantityMessage);
    }
}