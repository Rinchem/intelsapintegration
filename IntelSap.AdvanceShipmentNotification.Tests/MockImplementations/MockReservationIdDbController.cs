using IntelSap.Common.ReservationId;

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

    public void StoreReservationId(string orderNumber, string reservationNumber)
    {
        throw new NotImplementedException();
    }
}