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

    public record OriginalData
    (
        string Warehouse,
        string Lot,
        string ProductId,
        (decimal RequestQuantity, decimal WmsQuantity) Quantities
    );

    public List<(List<WmsInventoryV1> wmsItems, OriginalData original)> GetRequestedInventory
    (
        WasteUpdateEntity wasteUpdate
    )
    {
        try
        {
            Log.Debug("Updating inventory from WMS.");

            var itemsToWaste = wasteUpdate.LineItems.Select(item =>
                {
                    var wmsItems = (
                            from inventory in WmsDbContext.WmsInventory
                            where inventory.OwnerCode == "INTEL"
                            where inventory.WarehouseCode == item.Warehouse
                            where inventory.Lot == item.ProprietaryLotId
                            where inventory.EndUserPartNumber == item.ProprietaryProductId
                            select inventory)
                        .ToList();
                    var original = new OriginalData(
                        item.Warehouse,
                        item.ProprietaryLotId,
                        item.ProprietaryProductId,
                        (item.ProductQuantity, wmsItems.Sum(i => i.Quantity)));
                    return (wmsItems, original);
                })
                .ToList();

            return CheckForUnmatchedItems(itemsToWaste)
                ? itemsToWaste
                : throw new ChemStarTechnicalException("Unexpected error fetching WMS inventory.");
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to retrieve Inventory data from WMS.", e);
        }
    }

    private static bool CheckForUnmatchedItems
    (
        IEnumerable<(List<WmsInventoryV1> wmsItems, OriginalData original)> itemsToWaste
    )
    {
        var empties = itemsToWaste.Filter(item => item.wmsItems.IsNullOrEmpty()).ToList();
        if (!empties.Any()) return true;

        var unmatchedInventoryMessage =
            "No matching inventory data in WMS (Lot / ProductId):" +
            empties.Aggregate("", (message, empty) =>
                message + $"\n{empty.original.Lot} / {empty.original.ProductId}");
        throw new ChemStarDataException(unmatchedInventoryMessage);
    }
}