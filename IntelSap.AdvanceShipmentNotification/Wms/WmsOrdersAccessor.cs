using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IntelSap.AdvanceShipmentNotification.Wms;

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
    ///     Pulls new orders from the WMS database that contain a ShipFromWarehouseCode.
    /// </summary>
    /// <param name="orderLimit">Limits the amount of orders returned. i.e. set to 1 or 2 during testing.</param>
    /// <param name="hoursToLookBack"></param>
    /// <returns>List of Wms Orders</returns>
    public HashSet<string> PullNewOrderNames(int orderLimit, int hoursToLookBack)
    {
        Log.Debug("Pulling new orders from WMS.");

        using var wmsDbContext = new WmsDbContext(_optionsBuilder.Options);

        var relevantSkus = Configuration.InScopePartNumbers;
        var relevantTransactionType = _isFinal3B2 ? "SHIP" : "RPCK";
        var lookBackStartTime = DateTime.Now.AddHours(-1 * hoursToLookBack);
        var relevantTransactions = wmsDbContext.WmsOrderInventoryTransactions
            .Where(transaction =>
                transaction.Type == relevantTransactionType &&
                transaction.CreateStamp > lookBackStartTime &&
                relevantSkus.Contains(transaction.Sku!)
            )
            .Take(orderLimit);

        var relevantOrderNames = relevantTransactions
            .Select(transaction => transaction.OrderName ?? "")
            .ToHashSet(); //Only take unique order names

        return relevantOrderNames;
    }

    public WmsOrderV1? PullOrderDetails(string orderName)
    {
        using var wmsDbContext = new WmsDbContext(_optionsBuilder.Options);
        var order = wmsDbContext.WmsOrders
            .Where(order => order.Name == orderName)
            .Include(order =>
                order.InventoryTransactions
                    .Where(transaction =>
                        transaction.Type == (_isFinal3B2 ? "SHIP" : "RPCK")
                    )
            )
            .Include(order => order.Lines)
            .FirstOrDefault();
        return order;
    }
}