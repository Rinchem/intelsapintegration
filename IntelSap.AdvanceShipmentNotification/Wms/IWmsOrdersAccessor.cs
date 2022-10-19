using ChemStarWmsDataHelper.Models;

namespace IntelSap.AdvanceShipmentNotification.Wms;

public interface IWmsOrdersAccessor
{
    /// <summary>
    /// Pulls new orders from the WMS database that contain a ShipFromWarehouseCode.
    /// </summary>
    /// <param name="orderLimit"></param>
    /// <returns>List of Wms Orders.</returns>
    List<WmsOrderV1> PullNewOrders(int orderLimit);
}