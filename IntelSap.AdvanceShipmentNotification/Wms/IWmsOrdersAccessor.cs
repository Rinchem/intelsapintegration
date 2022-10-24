using ChemStarWmsDataHelper.Models;

namespace IntelSap.AdvanceShipmentNotification.Wms;

public interface IWmsOrdersAccessor
{
    /// <summary>
    ///     Pulls new orders from the WMS database that contain a ShipFromWarehouseCode.
    /// </summary>
    /// <param name="orderLimit"></param>
    /// <returns>List of Wms Orders.</returns>
    HashSet<string> PullNewOrderNames(int orderLimit, int hoursToLookBack);

    /// <summary>
    ///     Pulls order details for the given order name.
    /// </summary>
    /// <param name="orderName"></param>
    /// <returns></returns>
    WmsOrderV1? PullOrderDetails(string orderName);
}