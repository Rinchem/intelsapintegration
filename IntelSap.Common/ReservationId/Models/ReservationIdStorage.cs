namespace IntelSap.Common.ReservationId.Models;

public class ReservationIdStorage
{
    public int Id { get; set; }
    public string? ReservationNumber { get; set; }
    public string OrderName { get; set; }
    public string? CostCode { get; set; }
    public string? OrderStatus { get; set; }
    public DateTime? CreatedAtUtc { get; internal set; }
    public DateTime? UpdatedAtUtc { get; set; }
}