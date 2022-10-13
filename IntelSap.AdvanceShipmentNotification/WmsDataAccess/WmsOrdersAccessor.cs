using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IntelSap.AdvanceShipmentNotification.WmsDataAccess;

/// <summary>
/// Handles the interactions between the WMS database and the program.
/// </summary>
internal class WmsOrdersAccessor : IWmsOrdersAccessor
{
    private readonly bool _isFinal3B2;
    private readonly DbContextOptionsBuilder<WmsDbContext> _optionsBuilder;

    public WmsOrdersAccessor(string wmsConnectionString, bool isFinal3B2)
    {
        _isFinal3B2 = isFinal3B2;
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
        var orders = wmsDbContext.WmsOrders
            .Where(order => order.ShipFromWarehouseCode != null &&
                            order.IsOpen == 1 &&
                            order.OwnerCode == "Intel")
            .OrderByDescending(order => order.ModStamp)
            .Take(orderLimit)
            .ToList();

        // TODO: Still need to clarify scope of search.
        // TODO: filter orders that have already been processed

        //Load extra data
        // Final 3B2.
        if (_isFinal3B2)
        {
            orders.ForEach(order =>
            {
                wmsDbContext.Entry(order)
                    .Collection(o => o.InventoryTransactions)
                    .Query()
                    .Where(t => t.Type == "SHIP")
                    .Load();
            });

            return orders;
        }

        // Initial 3B2
        orders.ForEach(order =>
        {
            wmsDbContext.Entry(order)
                .Collection(o => o.InventoryTransactions)
                .Query()
                .Where(t => t.Type == "RPCK")
                .Load();
        });

        return orders;
    }
}