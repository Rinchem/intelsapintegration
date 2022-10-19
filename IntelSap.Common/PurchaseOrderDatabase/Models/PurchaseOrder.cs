using ChemStarDatabaseHelper.HelperClasses;

namespace IntelSap.Common.PurchaseOrderDatabase.Models;

public class PurchaseOrder : TimeStampedEntity
{
    public int Id { get; set; }
    public string Status { get; set; }
    public int NumberOfTimesCancelled { get; set; }
    public string PurchaseOrderNumber { get; set; }
    public string DesiredDeliveryDate { get; set; }
    public bool HasShipConfirmationBeenSent { get; set; }
    public virtual ICollection<PurchaseOrderLineItem> LineItems { get; set; }
}