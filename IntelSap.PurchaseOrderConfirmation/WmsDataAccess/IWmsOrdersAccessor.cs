using ChemStarWmsDataHelper.Models;

namespace IntelSap.PurchaseOrderConfirmation.WmsDataAccess;

public interface IWmsOrdersAccessor
{
    /// <summary>
    ///     Pulls new orders from the WMS database that contain a ShipFromWarehouseCode.
    /// </summary>
    /// <param name="orderLimit"></param>
    /// <returns>List of Wms Orders, or upon failure will return null.</returns>
    HashSet<string> PullNewOrderNames();

    WmsOrderV1? PullOrderDetails(string orderName);
}