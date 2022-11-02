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
                            where inventory.Lot == item.ProprietaryLotId
                            where inventory.EndUserPartNumber == item.ProprietaryProductId
                            select inventory)
                        .ToList();
                    var original = new OriginalData(
                        item.ProprietaryLotId,
                        item.ProprietaryProductId,
                        (item.ProductQuantity, wmsItems.Sum(i => i.Quantity)));
                    return (wmsItems, original);
                })
                .ToList();

            var empties = itemsToWaste.Filter(item => item.wmsItems.IsNullOrEmpty()).ToList();
            if (!empties.Any()) return itemsToWaste;

            var lotsAndPartNumbers = empties.Aggregate("", (message, emptyItem) =>
                (string) message.Concat(
                    $" {emptyItem.original.Lot}/{emptyItem.original.ProductId}"));
            throw new ChemStarTechnicalException(
                $"No matching inventory data in WMS (Lot/EndUserPartNumber):{lotsAndPartNumbers}.");
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to retrieve Inventory data from WMS.", e);
        }
    }
}