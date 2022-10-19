namespace IntelSap.Common.ReservationId;

public interface IReservationIdDb
{
    void StoreOrderInfo(string orderName, string? groupCostCode);
    string RetrieveReservationId(string orderNumber);
    void StoreReservationId(string orderNumber, string reservationId);
}