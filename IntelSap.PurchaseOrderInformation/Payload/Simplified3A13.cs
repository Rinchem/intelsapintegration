using IntelSap.PurchaseOrderInformation._3A13.Models;

namespace IntelSap.PurchaseOrderInformation.Payload;

public record Simplified3A13(Simplified3A13Header Header,
    List<Simplified3A13LineItem> Items);

public record Simplified3A13Header(string PurchaseOrderNumber, DateOnly ShipDate, string WarehouseCode);

public class Simplified3A13LineItem
{
    public string PurchaseOrderNumber { get; set; }
    public DateOnly DeliveryDate { get; set; }
    public string PlantCode { get; set; }
    public string SupplierCode { get; set; }
    public string LineNumber { get; set; }
    public string LineComments { get; set; }
    public string SubLineNumber { get; set; }
    public string UnitOfMeasure { get; set; }
    public string ProductNumber { get; set; }
    public int Quantity { get; set; }
    public string StorageLocation { get; set; }


    public Simplified3A13LineItem(PurchaseOrderInformationNotification payload, ProductLineItem lineItem,
        ProductSubLineItem subLineItem)
    {
        SupplierCode = payload
            .PurchaseOrderInformation
            .SoldBy
            .PartnerRoleDescription
            .BusinessDescription
            .PartnerBusinessIdentification
            .First(x => x.ProprietaryDomainIdentifier == "Supplier ID")
            .ProprietaryBusinessIdentifier;
        PurchaseOrderNumber = lineItem
            .DocumentReference
            .ProprietaryDocumentIdentifier;
        DeliveryDate = DateOnly.ParseExact(
            subLineItem
                .CurrentDeliveryDate
                .DateStamp,
            "yyyyMMdd'Z'"
        );
        PlantCode = lineItem
            .ShipTo
            .PartnerDescription
            .BusinessDescription
            .PartnerBusinessIdentification
            .First(x => x.ProprietaryDomainIdentifier == "Plant")
            .ProprietaryBusinessIdentifier;
        StorageLocation = lineItem
            .ShipTo
            .PartnerDescription
            .BusinessDescription
            .PartnerBusinessIdentification
            .First(x => x.ProprietaryDomainIdentifier == "Storage Location")
            .ProprietaryBusinessIdentifier;
        LineNumber = lineItem
            .ProductLineItemNumber
            .LineNumber;
        LineComments = lineItem
            .PurchaseOrderReference
            .SpecialHandlingInstruction
            .GlobalSpecialHandlingCode;
        SubLineNumber = subLineItem
            .ProductSubLineItemNumber
            .LineNumber;
        UnitOfMeasure = lineItem
            .GlobalProductUnitOfMeasureCode;
        ProductNumber = lineItem
            .ProductIdentification
            .PartnerProductIdentification
            .ProprietaryProductIdentifier;
        Quantity = (int)subLineItem.OrderQuantity.RemainingQuantity.ProductQuantity;
    }
}