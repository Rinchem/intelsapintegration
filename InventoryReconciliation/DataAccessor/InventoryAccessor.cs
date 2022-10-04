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
            var inventory = (from i in WmsDbContext.WmsInventory
                where i.OwnerCode == "INTEL"
                // where Configuration.SkuList.Exists(sku => i.Sku == sku)
                select i)
                .ToList()
                .Take(Configuration.OrderLimit).ToList();

            return inventory;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to retrieve Inventory data from WMS.", e);
        }
    }
}