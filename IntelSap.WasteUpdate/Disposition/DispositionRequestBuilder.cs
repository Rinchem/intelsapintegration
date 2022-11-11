using ChemStarCommon.Exceptions;
using ChemStarCoreApiHelper.Disposition.Payloads.v1;
using ChemStarWmsDataHelper.Models;

namespace IntelSap.WasteUpdate.Disposition;

public class DispositionRequestBuilder
{
    public DispositionRequest Build(List<List<WmsInventoryV1>> toBeWasted)
    {
        var dispositionItems = toBeWasted.SelectMany(items =>
        {
            if (items is null) throw new ChemStarTechnicalException("The WMS inventory was null.");

            return items.Select(inventory => new DispositionItem
            {
                InventoryId = inventory.Id,
                WarehouseCode = inventory.WarehouseCode,
                PartNumber = inventory.EndUserPartNumber,
                LotNumber = inventory.Lot,
                ExistingHoldCode = inventory.HoldCode,
                HoldCode = "WST"
            });
        });

        return new DispositionRequest
        {
            ReferenceId = "", // TODO: Add mapping
            Items = dispositionItems
        };
    }
}