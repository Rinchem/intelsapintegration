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

    public List<(List<WmsInventoryV1> wmsItems, WasteUpdateEntity.WasteUpdateDatum request)>
        GetRequestedInventory
        (
            WasteUpdateEntity wasteUpdate
        )
    {
        try
        {
            Log.Debug("Updating inventory from WMS.");

            List<(List<WmsInventoryV1> wmsItems, WasteUpdateEntity.WasteUpdateDatum request)>
                itemsToWaste = wasteUpdate.LineItems.Select(item =>
                (
                    (from inventory in WmsDbContext.WmsInventory
                        where inventory.OwnerCode == "INTEL"
                        where inventory.Lot == item.ProprietaryLotId
                        where inventory.EndUserPartNumber == item.ProprietaryProductId
                        select inventory).ToList(),
                    item
                )).ToList();

            var empties = itemsToWaste.Filter(item => item.Item1.IsNullOrEmpty()).ToList();
            if (!empties.Any()) return itemsToWaste;

            var lotsAndPartNumbers = empties.Aggregate("", (message, emptyItem) =>
                (string) message.Concat(
                    $" {emptyItem.request.ProprietaryLotId}" +
                    $"/{emptyItem.request.ProprietaryProductId}"));
            throw new ChemStarTechnicalException(
                $"No matching inventory data in WMS (Lot/EndUserPartNumber):{lotsAndPartNumbers}.");
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to update Inventory data from WMS.", e);
        }
    }
}