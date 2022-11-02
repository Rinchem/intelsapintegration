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
    ///     Pulls a list of order names from the WMS that have had a RCPT transaction created for them recently.
    /// </summary>
    /// <returns>List of Wms Orders</returns>
    public HashSet<string> PullNewOrderNames()
    {
        Log.Debug("Pulling new orders from WMS.");

        // TODO - Still need to clarify scope of search.
        var relevantSkus = Configuration.InScopePartNumbers;
        var relevantTransactionType = "RCPT";
        var lookBackStartTime = DateTime.Now.AddHours(-1 * Configuration.HoursToLookBack);
        var relevantTransactions = _wmsDbContext.WmsOrderInventoryTransactions
            .Where(t =>
                t.Type == relevantTransactionType &&
                t.CreateStamp > lookBackStartTime &&
                relevantSkus.Contains(t.Sku!) &&
                t.Order != null &&
                t.Order.IsOpen == 0
            )
            .OrderByDescending(t => t.CreateStamp)
            .Take(Configuration.OrderLimit);

        var relevantOrderNames = relevantTransactions
            .Select(transaction => transaction.OrderName ?? "")
            .ToHashSet();

        return relevantOrderNames;
    }

    public WmsOrderV1? PullOrderDetails(string orderName)
    {
        var order = _wmsDbContext.WmsOrders
            .Where(order => order.Name == orderName)
            .Include(order => order.InventoryTransactions)
            .FirstOrDefault();
        return order;
    }
}