using ChemStarCommon.Exceptions;
using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common.Outbound;
using Serilog;

namespace IntelSap.InventoryReconciliation.DataAccessor;

public class WmsInventoryAccessor : IDataAccessor<WmsInventoryV1>
{
    public WmsInventoryAccessor(IWmsDbContext dbContext) => WmsDbContext = dbContext;

    public IWmsDbContext WmsDbContext { get; set; }

    // TODO - I think this method name is too generic and doesn't tell a user much
    // by just looking at it. Should be renamed to give little more insight i.e. FetchWmsData
    public ICollection<WmsInventoryV1> FetchData()
    {
        try
        {
            Log.Debug("Fetching inventory from WMS");

            /* TODO - Suggestion - I think I spent very little time with LINQ before I randomly happened to get
             * put on ExtensionMethods but it threw me off seeing the first char right side of equal sign
             * being a '(' lol.
             * 
             * I think what feels weird here again is the manually set indentation. I don't necessarily like how 
             * it looks like with the predefined VStudio indentation either though.
             * 
             * Below is how it looks if you leave the parenthesis in-line and just use autoindent(just hitting enter)
             * 
             *  var inventories = (
                    from inventory in WmsDbContext.WmsInventory
                    where inventory.OwnerCode == "INTEL"
                    where Configuration.WarehouseList.Contains(inventory.WarehouseCode)
                    where Configuration.SkuList.Contains(inventory.Sku)
                    select inventory)
                    .ToList();
                Your way looks just as easy to read though so feel free to leave as-is.
             */
            var inventories =
            (
                from inventory in WmsDbContext.WmsInventory
                where inventory.OwnerCode == "INTEL"
                where Configuration.WarehouseList.Contains(inventory.WarehouseCode)
                where Configuration.SkuList.Contains(inventory.Sku)
                select inventory
            )
            .ToList();

            return inventories.Any()
                ? inventories
                : throw new ChemStarTechnicalException("No inventory data found in WMS.");
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to retrieve Inventory data from WMS.", e);
        }
    }
}