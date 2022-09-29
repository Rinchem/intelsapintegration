using IntelSapCommon.ReservationId;

namespace IntelSap.AdvanceShipmentNotification.Tests.MockImplementations;

public class MockReservationIdDbController : IReservationIdDbController
{
    public void StoreOrderNumber(string orderNumber)
    {
        throw new NotImplementedException();
    }

    public string RetrieveReservationNumber(string orderNumber)
    {
        throw new NotImplementedException();
    }
}