using ChemStarCommon.Exceptions;
using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using IntelSap.WasteUpdate.Domain;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace IntelSap.WasteUpdate.DataAccessor;

public class WmsInventoryAccessor
{
    public WmsInventoryAccessor(IWmsDbContext dbContext) => WmsDbContext = dbContext;

    public IWmsDbContext WmsDbContext { get; set; }

    public record WasteUpdateRequestAndMatchingInventory(
        WasteUpdateEntity.WasteUpdateDatum RequestWasteItem,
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
        Log.Debug("Updating inventory from WMS.");
        var itemsToWaste = QueryWmsForWaste(wasteUpdate);

        var unmatchedItems = GetUnmatchedItems(itemsToWaste);
        if (!unmatchedItems.Any()) return itemsToWaste;

        throw new ChemStarDataException(
            "No matching inventory data in WMS (Lot / ProductId):" +
            unmatchedItems.Aggregate("", (message, empty) =>
                message +
                $"\n{empty.RequestWasteItem.ProprietaryLotId} " +
                $"/ {empty.RequestWasteItem.ProprietaryProductId}"));
    }

    private List<WasteUpdateRequestAndMatchingInventory> QueryWmsForWaste
    (
        WasteUpdateEntity wasteUpdate
    )
    {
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

    private static List<WasteUpdateRequestAndMatchingInventory> GetUnmatchedItems
    (
        IEnumerable<WasteUpdateRequestAndMatchingInventory> itemsToWaste
    ) => itemsToWaste.Filter(item => item.MatchingInventoryItems.IsNullOrEmpty()).ToList();
}