using IntelSap.Common.ReservationId.Models;

namespace IntelSap.Common.ReservationId;

public interface IReservationIdDb
{
    void StoreOrderInfo(string orderName, string? groupCostCode);
    string? RetrieveReservationId(string orderName);
    void StoreReservationId(string orderName, string reservationId);
    void MarkOrderAsProcessed(string orderName, string processed);
    bool HasOrderBeenProcessed(string orderName);
    List<ReservationIdStorage> FindMatchingRecord(string orderName);
}