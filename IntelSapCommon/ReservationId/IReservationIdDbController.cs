namespace IntelSap.Common.ReservationId;

public interface IReservationIdDbController
{
    void StoreOrderNumber(string orderNumber);
    string RetrieveReservationNumber(string orderNumber);
    void StoreReservationId(string orderNumber, string reservationNumber);
}