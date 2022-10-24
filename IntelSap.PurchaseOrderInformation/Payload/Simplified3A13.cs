using IntelSap.PurchaseOrderInformation._3A13.Models;

namespace IntelSap.PurchaseOrderInformation.Payload;

public record Simplified3A13(Simplified3A13Header Header,
    List<Simplified3A13LineItem> Items);

public record Simplified3A13Header(string PurchaseOrderNumber, DateOnly ShipDate, string WarehouseCode)
{
    internal static Simplified3A13Header New(PurchaseOrderInformationNotification payload, ProductLineItem lineItem,
        ProductSubLineItem subLineItem)
    {
        var purchaseOrderNumber = lineItem
            .DocumentReference
            .ProprietaryDocumentIdentifier;
        var shipDate = DateOnly.ParseExact(
            subLineItem
                .CurrentDeliveryDate
                .DateStamp,
            "yyyyMMdd'Z'"
        );
        var warehouseCode = lineItem
            .ShipTo
            .PartnerDescription
            .BusinessDescription
            .PartnerBusinessIdentification
            .First(x => x.ProprietaryDomainIdentifier == "Plant")
            .ProprietaryBusinessIdentifier;
        return new Simplified3A13Header(purchaseOrderNumber, shipDate, warehouseCode);
    }
}

public record Simplified3A13LineItem(
    Simplified3A13Header Header,
    string PurchaseOrderNumber,
    DateOnly DeliveryDate,
    string PlantCode,
    string SupplierCode,
    string LineNumber,
    string LineComments,
    string SubLineNumber,
    string UnitOfMeasure,
    string ProductNumber,
    int Quantity,
    string StorageLocation
)
{
    public static Simplified3A13LineItem CreateInstance(Simplified3A13Header header,
        PurchaseOrderInformationNotification payload, ProductLineItem lineItem, ProductSubLineItem subLineItem)
    {
        var supplierCode = Configuration.SupplierAliasTable.GetAliasValueOrRawValue(
            payload
                .PurchaseOrderInformation
                .SoldBy
                .PartnerRoleDescription
                .BusinessDescription
                .PartnerBusinessIdentification
                .First(x => x.ProprietaryDomainIdentifier == "Supplier ID")
                .ProprietaryBusinessIdentifier
        ) ?? "";
        var purchaseOrderNumber = lineItem
            .DocumentReference
            .ProprietaryDocumentIdentifier;
        var deliveryDate = DateOnly.ParseExact(
            subLineItem
                .CurrentDeliveryDate
                .DateStamp,
            "yyyyMMdd'Z'"
        );
        var plantCode = lineItem
            .ShipTo
            .PartnerDescription
            .BusinessDescription
            .PartnerBusinessIdentification
            .First(x => x.ProprietaryDomainIdentifier == "Plant")
            .ProprietaryBusinessIdentifier;
        var storageLocation = lineItem
            .ShipTo
            .PartnerDescription
            .BusinessDescription
            .PartnerBusinessIdentification
            .First(x => x.ProprietaryDomainIdentifier == "Storage Location")
            .ProprietaryBusinessIdentifier;
        var lineNumber = lineItem
            .ProductLineItemNumber
            .LineNumber;
        var lineComments = lineItem
            .PurchaseOrderReference
            .SpecialHandlingInstruction
            .GlobalSpecialHandlingCode;
        var subLineNumber = subLineItem
            .ProductSubLineItemNumber
            .LineNumber;
        var unitOfMeasure = "UOM1"; //lineItem.GlobalProductUnitOfMeasureCode;
        var productNumber = lineItem
            .ProductIdentification
            .PartnerProductIdentification
            .ProprietaryProductIdentifier;
        var quantity = (int)subLineItem.OrderQuantity.RemainingQuantity.ProductQuantity;

        return new Simplified3A13LineItem(header, purchaseOrderNumber, deliveryDate, plantCode, supplierCode,
            lineNumber, lineComments, subLineNumber, unitOfMeasure, productNumber, quantity, storageLocation);
    }
}