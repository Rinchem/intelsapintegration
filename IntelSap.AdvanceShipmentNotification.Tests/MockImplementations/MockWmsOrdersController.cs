using ChemStarWmsDataHelper.Models;
using IntelSapIntegration.AdvanceShipmentNotification.Database.Wms;

namespace IntelSap.AdvanceShipmentNotification.Tests.MockImplementations;

public class MockWmsOrdersController : IWmsOrdersController
{
    public int SetPullOrdersToFail;



    public List<WmsOrderV1>? PullNewOrders(int orderLimit)
    {
        return null;


        if (SetPullOrdersToFail == 1)

        throw new NotImplementedException();
    }
}