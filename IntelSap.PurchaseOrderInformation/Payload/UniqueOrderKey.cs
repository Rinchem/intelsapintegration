using IntelSap.Common.PurchaseOrderDatabase.Models;

namespace IntelSap.PurchaseOrderInformation.Payload;

public record UniqueOrderKey(string PurchaseOrderNumber, string DesiredDeliveryDate)
{
    public UniqueOrderKey(Simplified3A13 simplified3A13) : this(
        simplified3A13.Header.PurchaseOrderNumber,
        simplified3A13.Header.ShipDate.ToString("yyyyMMdd")
    )
    {
    }

    public UniqueOrderKey(PurchaseOrder purchaseOrder) : this(
        purchaseOrder.PurchaseOrderNumber,
        DateOnly.Parse(purchaseOrder.DesiredDeliveryDate).ToString("yyyyMMdd")
    )
    {
    }
}