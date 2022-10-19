namespace IntelSap.Common.ReservationId;

public interface IReservationIdDb
{
    void StoreOrderNumber(string orderNumber);
    string RetrieveReservationId(string orderNumber);
    void StoreReservationId(string orderNumber, string reservationId);
}