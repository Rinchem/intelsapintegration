using ChemStarWmsDataHelper.Models;

namespace IntelSap.WasteUpdate.Payload;

public class WasteService
{
    public string UpdateWaste(List<List<WmsInventoryV1>> select)
    {
        // TODO: Send update to disposition
        // If a list is empty don't try

        // IDispositionController
        // DispositionRequestBuilder.Build()
        // DispositionToTecSysController.TrySendDispositionToTecSys

        // Send back data dependent on the returned DispositionResponse
        //    bool isSuccessful,
        //    string referenceId, 
        //    string status, 
        //    string statusDetails,
        //    IEnumerable<DispositionItemResponse > itemResponses

        // OLD CODE
        // foreach (var item in wmsLineItemsToUpdate) item.HoldCode = "WST";
        // WmsDbContext.WmsInventory.UpdateRange(wmsLineItemsToUpdate);

        throw new NotImplementedException();
    }
}