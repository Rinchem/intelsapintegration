using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IntelSapIntegration.PurchaseOrderConfirmation.Database.Wms;

internal class WmsOrdersController
{
    private readonly WmsDbContext _wmsDbContext;

    public WmsOrdersController(string wmsConnection)
    {
        var optionsBuilder = new DbContextOptionsBuilder<WmsDbContext>();
        optionsBuilder.UseSqlServer(wmsConnection);
        _wmsDbContext = new WmsDbContext(optionsBuilder.Options);
    }

    public List<WmsOrderV1>? PullNewOrders()
    {
        Log.Debug("Pulling new orders from WMS.");

        try
        {
            var order = _wmsDbContext.WmsOrders
                .Where(order => order.ShipToWarehouseCode != null &&
                                order.OwnerCode == "INTEL" &&
                                order.IsOpen == 0)
                .OrderByDescending(order => order.CreateStamp)
                .Take(1)
                .ToList();
            return order;
        }
        catch (Exception e)
        {
            Log.Error(e, "Failure to pull orders from WMS.");
            return null;
        }
    }
}