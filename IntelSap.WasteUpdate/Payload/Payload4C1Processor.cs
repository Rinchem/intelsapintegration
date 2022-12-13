using ChemStarCommon.Exceptions;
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
        if (!updateSuccessful)
            throw new ChemStarTechnicalException("Waste update request unsuccessful.");

        var statusEmailSent = SendStatusUpdateEmail(
            requestedInventory.Select(i => i.wmsItems));
        var quantityEmailSent = SendMismatchedQuantityEmail(
            requestedInventory.Select(i => i.original));

        if (!statusEmailSent)
        {
            throw new ChemStarDataException(
                "Failed to send warehouse email update for inventory changes " +
                "(Warehouse / Lot / ProductId):" +
                requestedInventory.Aggregate("", (message, item) =>
                    message +
                    $"\n{item.original.Warehouse} " +
                    $"/ {item.original.Lot} " +
                    $"/ {item.original.ProductId}"));
        }

        return !quantityEmailSent;
    }

    private bool SendStatusUpdateEmail
    (
        IEnumerable<List<WmsInventoryV1>> wasteUpdated
    )
    {
        var message =
            "The following inventory has been identified as waste by the end user:" +
            wasteUpdated.Aggregate("", (message, item) =>
                message +
                $"\nWarehouse: {item.First().WarehouseCode}" +
                $"/ SKU: {item.First().Sku} " +
                $"/ Lot: {item.First().Lot} " +
                $"/ Quantity: {item.Sum(i => i.Quantity)} {item.First().UnitOfMeasure}");
        return _emailer.TrySendInventoryUpdateEmail(message, Configuration.WarehouseEmailAddresses);
    }

    private bool SendMismatchedQuantityEmail
    (
        IEnumerable<WmsInventoryAccessor.OriginalData> originals
    )
    {
        var mismatchedQuantityItems = originals
            .Filter(i => i.Quantities.WmsQuantity != i.Quantities.RequestQuantity)
            .ToList();
        if (!mismatchedQuantityItems.Any()) return false;

        var message =
            "The requested quantity for the following items did not match our data:\n" +
            "([Lot / ProductId]: Requested Quantity | Actual Quantity)" +
            mismatchedQuantityItems.Aggregate("", (message, item) =>
                message +
                $"\n[{item.Lot} / {item.ProductId}]: " +
                $"{item.Quantities.RequestQuantity} | {item.Quantities.WmsQuantity}");
        return _emailer.TrySendDataSupportEmail(message);
    }
}