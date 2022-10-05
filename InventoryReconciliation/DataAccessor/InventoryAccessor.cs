using ChemStarCommon.Exceptions;
using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using Serilog;

namespace InventoryReconciliation.DataAccessor;

public class InventoryAccessor : IDataAccessor<WmsInventoryV1>
{
    public InventoryAccessor(IWmsDbContext dbContext) => WmsDbContext = dbContext;

    public IWmsDbContext WmsDbContext { get; set; }

    public ICollection<WmsInventoryV1> FetchData()
    {
        try
        {
            Log.Debug("Fetching orders from WMS");

            // return new List<WmsInventoryV1>();
            var inventories = (from inventory in WmsDbContext.WmsInventory
                    where inventory.OwnerCode == "INTEL"
                    // where Configuration.SkuList.Exists(sku => i.Sku == sku)
                    select inventory)
                .ToList()
                .Take(Configuration.OrderLimit).ToList();

            return inventories;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to retrieve Inventory data from WMS.", e);
        }
    }
}