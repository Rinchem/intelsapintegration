using ChemStarCommon.Exceptions;
using ChemStarCoreApiHelper.Disposition.Payloads.v1;
using ChemStarWmsDataHelper.Models;

namespace IntelSap.WasteUpdate.Disposition;

public class WasteDispositionRequestBuilder : IDispositionRequestBuilder
{
    public DispositionRequest Build(List<WmsInventoryV1> toBeWasted)
    {
        if (toBeWasted is null) throw new ChemStarTechnicalException("The WMS inventory was null.");

        var dispositionItems = toBeWasted.Select(inventory =>
            new DispositionItem
            {
                InventoryId = inventory.Id,
                WarehouseCode = inventory.WarehouseCode,
                PartNumber = inventory.EndUserPartNumber,
                LotNumber = inventory.Lot,
                ExistingHoldCode = inventory.HoldCode,
                HoldCode = "WST"
            });

        return new DispositionRequest
        {
            ReferenceId = "", // TODO: Add mapping.
            Items = dispositionItems
        };
    }
}