using ChemStarWmsDataHelper.Models;
using IntelSap.AdvanceShipmentNotification.Wms;

namespace IntelSap.AdvanceShipmentNotification.Tests.MockImplementations;

public class MockWmsOrdersController : IWmsOrdersAccessor
{
    public int SetPullOrdersToFail;

    public List<WmsOrderV1> PullNewOrders(int orderLimit)
    {
        throw new NotImplementedException();
    }
}