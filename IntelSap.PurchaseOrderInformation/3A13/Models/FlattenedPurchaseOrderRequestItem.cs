using IntelSap.PurchaseOrderInformation._3A13.Models;

namespace IntelSap.PurchaseOrderInformation._3A13.Builder
{
    public class FlattenedPurchaseOrderRequestItem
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
        public double Quantity { get; set; }
        public string StorageLocation { get; set; }


        public FlattenedPurchaseOrderRequestItem(PurchaseOrderInformationNotification payload, ProductLineItem lineItem,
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
            Quantity = subLineItem.OrderQuantity.RemainingQuantity.ProductQuantity;
        }

        public static IEnumerable<FlattenedPurchaseOrderRequestItem> BuildFromPurchaseOrderPayload(
            PurchaseOrderInformationNotification payload)
        {
            var result = payload
                .PurchaseOrderInformation
                .ProductLineItem
                .SelectMany(
                    lineItem => lineItem
                        .ProductSubLineItem
                        .Select(
                            subLineItem =>
                                new FlattenedPurchaseOrderRequestItem(payload, lineItem, subLineItem)
                        )
                );
            return result;
        }
    }
}
