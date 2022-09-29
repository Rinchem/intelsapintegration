using ChemStarWmsDataHelper.Models;

namespace IntelSapIntegration.AdvanceShipmentNotification.Database.Wms;

public interface IWmsOrdersController
{
    /// <summary>
    /// Pulls new orders from the WMS database that contain a ShipFromWarehouseCode.
    /// </summary>
    /// <param name="orderLimit"></param>
    /// <returns>List of Wms Orders, or upon failure will return null.</returns>
    List<WmsOrderV1> PullNewOrders(int orderLimit);
}