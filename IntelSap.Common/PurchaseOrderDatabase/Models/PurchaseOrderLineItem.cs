using ChemStarDatabaseHelper.HelperClasses;

namespace IntelSap.Common.PurchaseOrderDatabase.Models
{
    public class PurchaseOrderLineItem : TimeStampedEntity
    {
        public int Id { get; set; }
        public int PurchseOrderHeaderId { get; set; }
        public string RequestedUnitOfMeasure { get; set; }
        public int RequestedQuantity { get; set; }
        public string DeliveryLineNumber { get; set; }
        public string PurchaseOrderLineNumber { get; set; }
        public string EndUserPartNumber { get; set; }
        public string StorageLocation { get; set; }
        public string PlantCode { get; set; }

        public PurchaseOrder Header { get; set; }
    }
}
