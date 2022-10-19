using IntelSap.Common.ReservationId;

namespace IntelSap.AdvanceShipmentNotification.Tests.MockImplementations;

public class MockReservationIdDb : IReservationIdDb
{
    public void StoreOrderNumber(string orderNumber)
    {
        throw new NotImplementedException();
    }

    public string RetrieveReservationId(string orderNumber)
    {
        throw new NotImplementedException();
    }

    public void StoreReservationId(string orderNumber, string reservationId)
    {
        throw new NotImplementedException();
    }
}