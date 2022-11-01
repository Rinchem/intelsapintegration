using IntelSap.Common.ReservationId.Models;

namespace IntelSap.Common.ReservationId;

public interface IReservationIdDb
{
    ReservationIdStorage StoreOrderInfo(string orderName, string costCode);
    void StoreReservationId(string orderName, string costCode, string reservationId);
    void MarkOrderAsProcessed(string orderName, string processed);
    bool HasOrderBeenProcessed(string orderName);
    List<ReservationIdStorage> FindMatchingRecords(string orderName, string costCode);
    List<ReservationIdStorage> FindMatchingRecords(string orderName);
}