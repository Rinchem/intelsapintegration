using ChemStarWmsDataHelper.Models;
using IntelSapIntegration.AdvanceShipmentNotification.DataAccessor.Wms;

namespace IntelSap.AdvanceShipmentNotification.Tests.MockImplementations;

public class MockWmsOrdersController : IWmsOrdersAccessor
{
    public int SetPullOrdersToFail;



    public List<WmsOrderV1>? PullNewOrders(int orderLimit)
    {
        return null;


        if (SetPullOrdersToFail == 1)

        throw new NotImplementedException();
    }
}