using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class ShipmentReceiptNotificationLineItemBuilder
{
    public static List<ShipmentReceiptNotificationLineItem> Build(
        List<Simple4B2Line> simple4B2Lines,
        string globalCountryCode)
    {
        return simple4B2Lines.Select(simple4B2Line =>
        {
            var totalProductQuantity = simple4B2Line.SubLineItems.Sum(lot => lot.Quantity);
            var simple4B2ProductInfo = simple4B2Line.ProductInfo;
            return new ShipmentReceiptNotificationLineItem
            {
                DocumentSubLineReference =
                {
                    GlobalDocumentReferenceTypeCode = "Purchase Order",
                    LineNumber = simple4B2ProductInfo.PurchaseOrderLineNumber,
                    ProprietaryDocumentIdentifier = simple4B2ProductInfo.PurchaseOrderNumber
                },
                GlobalProductUnitOfMeasureCode = simple4B2ProductInfo.UnitOfMeasure,
                LotReference = simple4B2Line.SubLineItems.Select(simple4B2Lot =>
                    new LotReference
                    {
                        ExpiryDate =
                        {
                            DateStamp = simple4B2Lot.Info.ExpirationDate
                        },
                        ReceivedLot =
                        {
                            ProprietaryLotIdentifier = simple4B2Lot.Info.LotNumber
                        },
                        ReceivedLotQuantity =
                        {
                            ProductQuantity = simple4B2Lot.Quantity
                        }
                    }
                ).ToList(),
                ManufacturerProfile = new ManufacturerProfile
                {
                    ManufactureDate =
                    {
                        DateStamp = DateTime.Now.ToString("yyyyMMddZ")
                    },
                    CountryOfOrigin =
                    {
                        GlobalCountryCode = globalCountryCode
                    }
                },
                ProductIdentification = new ProductIdentification
                {
                    PartnerProductIdentification =
                    {
                        GlobalPartnerClassificationCode = "End User",
                        ProprietaryProductIdentifier = simple4B2ProductInfo.ProprietaryProductIdentifier,
                        RevisionIdentifier =
                        {
                            FreeFormText = "Project"
                        }
                    }
                },
                QuantityInformation = new QuantityInformation
                {
                    AcceptedQuantity =
                    {
                        ProductQuantity = totalProductQuantity
                    },
                    ReceivedQuantity =
                    {
                        ProductQuantity = totalProductQuantity
                    }
                }
            };
        }).ToList();
    }
}