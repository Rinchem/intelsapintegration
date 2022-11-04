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
        WasteService wasteService,
        IEmailController emailer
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
        var updateSuccessful = _wasteService.UpdateWaste(
            requestedInventory.Select(i => i.wmsItems).ToList());
        var (statusEmailSent, quantityEmailSent) = SendWasteUpdateEmails(
            updateSuccessful,
            requestedInventory.Select(i => i.wmsItems),
            requestedInventory.Select(i => i.original));
        return updateSuccessful && statusEmailSent && !quantityEmailSent;
    }

    private (bool statusEmailSent, bool quantityEmailSent) SendWasteUpdateEmails
    (
        bool updateSuccessful,
        IEnumerable<List<WmsInventoryV1>> wasteUpdated,
        IEnumerable<WmsInventoryAccessor.OriginalData> originals
    )
    {
        if (!updateSuccessful) return (false, false);
        var statusEmailSent = TrySendStatusUpdateEmail(updateSuccessful, wasteUpdated);
        var quantityEmailSent = TrySendMismatchedQuantityEmail(originals);
        return (statusEmailSent, quantityEmailSent);
    }

    private bool TrySendStatusUpdateEmail
    (
        bool updateSuccessful,
        IEnumerable<List<WmsInventoryV1>> wasteUpdated
    )
    {
        // TODO: TrySendWarehouseUpdateEmail (IntegrationUtilities)
        // Email Rinchem warehouse operations notifying of necessary scrap
        return false; //_emailer.TrySendWarehouseUpdateEmail(updateSuccessful, wasteUpdated);
    }

    private bool TrySendMismatchedQuantityEmail
    (
        IEnumerable<WmsInventoryAccessor.OriginalData> originals
    )
    {
        var mismatchedQuantityItems = originals
            .Filter(i => i.Quantities.WmsQuantity != i.Quantities.RequestQuantity)
            .ToList();
        if (!mismatchedQuantityItems.Any()) return false;

        var mismatchedQuantityMessage = mismatchedQuantityItems.Select(i =>
            $"\n{i.Lot}/{i.ProductId}: {i.Quantities.RequestQuantity} | {i.Quantities.WmsQuantity}");

        return _emailer.TrySendDataSupportEmail(
            "The requested quantity for the following items did not match our data.\n" +
            "[Lot/ProductId]: Requested Quantity | Actual Quantity" +
            mismatchedQuantityMessage);
    }
}