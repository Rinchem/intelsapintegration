namespace IntelSap.Common.ReservationId.Models;

public class ReservationIdStorage
{
    public int Id { get; set; }
    public string ReservationNumber { get; set; }
    public string OrderNumber { get; set; }
    public DateTime? CreatedAtUtc { get; internal set; }
}