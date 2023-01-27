using ChemStarCommon.Exceptions;
using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using IntelSap.WasteUpdate.Domain;
using Serilog;

namespace IntelSap.WasteUpdate.DataAccessor;

public class WmsInventoryAccessor
{
    public WmsInventoryAccessor(IWmsDbContext dbContext) => WmsDbContext = dbContext;

    public IWmsDbContext WmsDbContext { get; set; }

    public record WasteUpdateRequestAndMatchingInventory(
        WasteUpdateDatum RequestWasteItem,
        List<WmsInventoryV1> MatchingInventoryItems)
    {
        public decimal RequestQuantity => RequestWasteItem.ProductQuantity;
        public decimal MatchingWmsQuantity => MatchingInventoryItems.Sum(i => i.Quantity);
    }

    public List<WasteUpdateRequestAndMatchingInventory> GetRequestedInventory
    (
        WasteUpdateEntity wasteUpdate
    )
    {
        Log.Debug("Fetching requested Inventory data from WMS.");
        try
        {
            return wasteUpdate.LineItems.Select(requestedItem =>
            {
                var wmsItems = (
                        from inventory in WmsDbContext.WmsInventory
                        where inventory.OwnerCode == "INTEL"
                        where inventory.WarehouseCode == requestedItem.Warehouse
                        where inventory.Lot == requestedItem.ProprietaryLotId
                        where inventory.EndUserPartNumber == requestedItem.ProprietaryProductId
                        select inventory)
                    .ToList();
                return new WasteUpdateRequestAndMatchingInventory(requestedItem, wmsItems);
            }).ToList();
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to retrieve Inventory data from WMS.", e);
        }
    }
}
