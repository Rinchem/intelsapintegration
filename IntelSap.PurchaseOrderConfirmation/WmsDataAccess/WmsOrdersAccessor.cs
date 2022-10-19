using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IntelSap.PurchaseOrderConfirmation.WmsDataAccess;

/// <summary>
///     Handles the interactions between the WMS database and the program.
/// </summary>
internal class WmsOrdersAccessor : IWmsOrdersAccessor
{
    private readonly WmsDbContext _wmsDbContext;

    public WmsOrdersAccessor(WmsDbContext wmsDbContext)
    {
        _wmsDbContext = wmsDbContext;
    }

    /// <summary>
    ///     Pulls new orders from the WMS database that contain a ShipFromWarehouseCode.
    /// </summary>
    /// <param name="orderLimit">Limits the amount of orders returned. i.e. set to 1 or 2 during testing.</param>
    /// <returns>List of Wms Orders</returns>
    public List<WmsOrderV1> PullNewOrders(int orderLimit)
    {
        Log.Debug("Pulling new orders from WMS.");

        // TODO - Still need to clarify scope of search.
        var orders = _wmsDbContext.WmsOrders
            .Where(order => order.ShipToWarehouseCode != null &&
                            order.IsOpen == 0 &&
                            order.OwnerCode == "INTEL" &&
                            order.ShipToWarehouseCode == "11")
            .OrderByDescending(order => order.CreateStamp)
            .Take(orderLimit)
            .ToList();

        Log.Debug($"Found {orders.Count} orders.");

        //TODO: filter orders that have already been processed

        //Load extra data
        orders.ForEach(order =>
        {
            _wmsDbContext.Entry(order)
                .Collection(o => o.InventoryTransactions)
                .Query()
                .Where(t => t.Type == "RCPT")
                .Load();
        });


        return orders;
    }
}