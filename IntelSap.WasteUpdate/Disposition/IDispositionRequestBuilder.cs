using ChemStarCoreApiHelper.Disposition.Payloads.v1;
using ChemStarWmsDataHelper.Models;

namespace IntelSap.WasteUpdate.Disposition;

public interface IDispositionRequestBuilder
{
    public DispositionRequest Build(List<WmsInventoryV1> requestedInventory);
}