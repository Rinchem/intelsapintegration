using ChemStarEmailHelper;
using IntelSap.Common.Inbound;
using IntelSap.WasteUpdate.DataAccessor;
using IntelSap.WasteUpdate.Domain;
using Serilog;

namespace IntelSap.WasteUpdate.Payload;

public class Payload4C1Processor : IPayloadProcessor<WasteUpdateEntity>
{
    private readonly WmsInventoryAccessor _wmsAccessor;
    private readonly IEmailController _emailer;

    public Payload4C1Processor(WmsInventoryAccessor wmsAccessor, IEmailController emailer)
    {
        _wmsAccessor = wmsAccessor;
        _emailer = emailer;
    }

    public bool ProcessPayload(WasteUpdateEntity payload)
    {
        Log.Debug("Processing waste update data.");

        var requestedInventory = _wmsAccessor.GetRequestedInventory(payload);

        var response = _wasteService.UpdateWaste(requestedInventory.Select(i => i.wmsItems));
        // IDispositionController
        // DispositionRequestBuilder.Build()
        // DispositionToTecSysController.TrySendDispositionToTecSys

        // SendWasteUpdateEmails(requestedInventory); // (Email those corresponding to results)

        return HandleResponse(response); // (Handle response appropriately)
    }

    private bool HandleResponse(string response)
    {
        throw new NotImplementedException();
    }

    private bool SendWasteUpdateEmails(List<WasteUpdateEntity.WasteUpdateDatum> updatedItems)
    {
        // Email Rinchem (warehouse) operations notifying of necessary scrap
        // If total quantity doesn't match 4C1 to WMS send an email noting quantities don't match
        var updateResults = _wmsAccessor.UpdateWaste(payload);

        if (updateResults.Any()) SendWasteUpdateEmail(updateResults.Select(r => r.item).ToList());
        else return false;

        var unequalQuantityItems = updateResults
            .Filter(r => r.item.ProductQuantity != r.wmsQuantity)
            .ToList();
        if (unequalQuantityItems.Any()) SendMismatchedQuantityEmail(unequalQuantityItems);

        // FROM WMSINVENTORYACCESSOR, OLD CODE
        updateResults.Add((item, wasted.Sum(i => i.Quantity)));
        wmsLineItemsToUpdate.AddRange(wasted);

        foreach (var item in wmsLineItemsToUpdate) item.HoldCode = "WST";
        WmsDbContext.WmsInventory.UpdateRange(wmsLineItemsToUpdate);

        throw new NotImplementedException();
    }

    private bool SendMismatchedQuantityEmail
    (
        List<(WasteUpdateEntity.WasteUpdateDatum, decimal wmsQuantity)> mismatchedQuantityItems
    )
    {
        throw new NotImplementedException();
    }
}