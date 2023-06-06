using IntelSap.Common.ReservationId;
using IntelSap.Common.ReservationId.Models;

namespace IntelSap.AdvanceShipmentNotification.Tests.MockImplementations;

public class MockReservationIdDb : IReservationIdDb
{
    public void StoreOrderInfo(string orderName, string? groupCostCode)
    {
        throw new NotImplementedException();
    }

    public string RetrieveReservationId(string orderName)
    {
        throw new NotImplementedException();
    }

    public void StoreReservationId(string orderName, string reservationId)
    {
        throw new NotImplementedException();
    }

    public void MarkOrderAsProcessed(string orderName, string processed)
    {
        throw new NotImplementedException();
    }

    public bool HasOrderBeenProcessed(string orderName)
    {
        throw new NotImplementedException();
    }

    public List<ReservationIdStorage> FindMatchingRecord(string orderName)
    {
        throw new NotImplementedException();
    }
}