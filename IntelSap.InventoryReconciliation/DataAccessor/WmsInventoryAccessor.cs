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

    public ICollection<WmsInventoryV1> FetchData()
    {
        try
        {
            Log.Debug("Fetching inventory from WMS");

            var inventories = (from inventory in WmsDbContext.WmsInventory
                    where inventory.OwnerCode == "INTEL"
                    // where Configuration.SkuList.Exists(sku => inventory.Sku == sku)
                    // where Configuration.WarehouseList.Exists(
                    //     warehouse => inventory.WarehouseCode == warehouse)
                    select inventory)
                .Take(Configuration.InventoryLimit).ToList();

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