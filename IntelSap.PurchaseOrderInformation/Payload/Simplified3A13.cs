using IntelSap.PurchaseOrderInformation._3A13.Models;

namespace IntelSap.PurchaseOrderInformation.Payload;

public record Simplified3A13(Simplified3A13Header Header,
    List<Simplified3A13LineItem> Items);

public record Simplified3A13Header
{
    public string PurchaseOrderNumber { get; init; }
    public DateOnly ShipDate { get; init; }
    public string WarehouseCode { get; init; }

    public Simplified3A13Header(PurchaseOrderInformationNotification payload, ProductLineItem lineItem,
        ProductSubLineItem subLineItem)
    {
        PurchaseOrderNumber = lineItem
            .DocumentReference
            .ProprietaryDocumentIdentifier;
        ShipDate = DateOnly.ParseExact(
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
        WarehouseCode = Configuration.WarehouseAliasTable.GetAliasValueOrRawValue(plantCode) ?? "";
    }
}

public record Simplified3A13LineItem
{
    public Simplified3A13Header Header { get; init; }
    public string PurchaseOrderNumber { get; init; }
    public DateOnly DeliveryDate { get; init; }
    public string PlantCode { get; init; }
    public string SupplierCode { get; init; }
    public string LineNumber { get; init; }
    public string LineComments { get; init; }
    public string SubLineNumber { get; init; }
    public string UnitOfMeasure { get; init; }
    public string ProductNumber { get; init; }
    public int Quantity { get; init; }
    public string StorageLocation { get; init; }

    public Simplified3A13LineItem(
        Simplified3A13Header header,
        PurchaseOrderInformationNotification payload,
        ProductLineItem lineItem,
        ProductSubLineItem subLineItem
    )
    {
        Header = header;
        SupplierCode = Configuration.SupplierAliasTable.GetAliasValueOrRawValue(
            payload
                .PurchaseOrderInformation
                .SoldBy
                .PartnerRoleDescription
                .BusinessDescription
                .PartnerBusinessIdentification
                .First(x => x.ProprietaryDomainIdentifier == "Supplier ID")
                .ProprietaryBusinessIdentifier
        ) ?? "";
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
        ProductNumber = lineItem
            .ProductIdentification
            .PartnerProductIdentification
            .ProprietaryProductIdentifier;
        var productAliasInfo = Configuration.ProductAliasTable.GetAliasObjectOrNull(ProductNumber);
        UnitOfMeasure = productAliasInfo?.RinchemUom ?? lineItem.GlobalProductUnitOfMeasureCode;
        Quantity = (int)(subLineItem.OrderQuantity.RemainingQuantity.ProductQuantity /
            productAliasInfo?.RinchemUomConversionFactor ?? 1);
    }
}