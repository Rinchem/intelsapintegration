using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IntelSapIntegration.AdvanceShipmentNotification.Database.Wms;

/// <summary>
/// Handles the interactions between the WMS database and the program.
/// </summary>
internal class WmsOrdersController : IWmsOrdersController
{
    private readonly DbContextOptionsBuilder<WmsDbContext> _optionsBuilder;

    public WmsOrdersController(string wmsConnectionString)
    {
        _optionsBuilder = new DbContextOptionsBuilder<WmsDbContext>();
        _optionsBuilder.UseSqlServer(wmsConnectionString);
    }

    /// <summary>
    /// Pulls new orders from the WMS database that contain a ShipFromWarehouseCode.
    /// </summary>
    /// <param name="orderLimit">Limits the amount of orders returned. i.e. set to 1 or 2 during testing.</param>
    /// <returns>List of Wms Orders</returns>
    public List<WmsOrderV1> PullNewOrders(int orderLimit)
    {
        Log.Debug("Pulling new orders from WMS.");

        using var wmsDbContext = new WmsDbContext(_optionsBuilder.Options);
        var order = wmsDbContext.WmsOrders
            .Where(order => order.ShipFromWarehouseCode != null &&
                            order.IsOpen == 1 &&
                            order.OwnerCode == "Intel")
            .OrderByDescending(order => order.ModStamp)
            .Take(orderLimit)
            .ToList();

        // TODO - Still need to clarify scope of search.

        return order;
    }
}