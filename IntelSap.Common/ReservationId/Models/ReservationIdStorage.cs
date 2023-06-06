using ChemStarDatabaseHelper.HelperClasses;

namespace IntelSap.Common.ReservationId.Models;

public class ReservationIdStorage : TimeStampedEntity
{
    public int Id { get; set; }
    public string? ReservationNumber { get; set; }
    public string OrderName { get; set; }
    public string? CostCode { get; set; }
    public string? OrderStatus { get; set; }
}