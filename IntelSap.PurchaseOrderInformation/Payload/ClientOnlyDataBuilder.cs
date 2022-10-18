using IntelSap.Common.PurchaseOrderDatabase.Models;
using IntelSap.PurchaseOrderInformation._3A13.Builder;

namespace IntelSap.PurchaseOrderInformation.Payload;

public class ClientOnlyDataBuilder
{
    public static PurchaseOrder BuildClientOnlyHeaderData(PurchaseOrder? existingClientOnlyData,
        Simplified3A13Header simplified3A13Header)
    {
        var clientOnlyData = existingClientOnlyData ?? new PurchaseOrder();
        clientOnlyData.Status = "Valid";
        clientOnlyData.PurchaseOrderNumber = simplified3A13Header.PurchaseOrderNumber;
        clientOnlyData.DesiredDeliveryDate = simplified3A13Header.ShipDate.ToString("yyyy-MM-dd");

        return clientOnlyData;
    }

    public static PurchaseOrderLineItem BuildClientOnlyLineData(Simplified3A13LineItem line) =>
        new()
        {
            RequestedUnitOfMeasure = line.UnitOfMeasure,
            RequestedQuantity = line.Quantity,
            DeliveryLineNumber = line.LineNumber,
            PurchaseOrderLineNumber = line.LineNumber,
            EndUserPartNumber = line.ProductNumber,
            StorageLocation = line.StorageLocation
        };
}