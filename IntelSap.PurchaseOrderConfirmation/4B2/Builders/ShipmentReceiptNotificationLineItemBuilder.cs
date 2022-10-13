using ChemStarWmsDataHelper.Models;
using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class ShipmentReceiptNotificationLineItemBuilder
{
    public static List<ShipmentReceiptNotificationLineItem> Build(
        WmsOrderV1 wmsOrder)
    {
        var lines = new List<ShipmentReceiptNotificationLineItem>();
        // LINE ITEMS
        foreach (var lineItem in wmsOrder.Lines)
        {
            ShipmentReceiptNotificationLineItem newLineItem = new()
            {
                DocumentSubLineReference =
                {
                    GlobalDocumentReferenceTypeCode = "Purchase Order",
                    LineNumber = 1, //TODO Pull From ClientOnly DB.
                    ProprietaryDocumentIdentifier = 1 // TODO Pull From ClientOnly DB.
                },
                GlobalProductUnitOfMeasureCode = lineItem.UnitOfMeasure,
                LotReference =
                {
                    ReceivedLot =
                    {
                        // newLineItem.LotReference.ExpiryDate.DateStamp = lineItem.ExpirationDate; //TODO Needs property added.
                        ProprietaryLotIdentifier = lineItem.Lot // TODO Highlighted in red.
                    },
                    ReceivedLotQuantity =
                    {
                        ProductQuantity = Convert.ToInt32(lineItem.CompletedQuantity) // TODO is this Trans.Qty?
                    }
                },
                ManufacturerProfile =
                {
                    CountryOfOrigin =
                    {
                        // newLineItem.ManufacturerProfile.ManufactureDate.DateStamp = lineItem.ManufacturerDate; //TODO Needs property added.
                        // newLineItem.ManufacturerProfile.ReceivedProductSerialNumber.ProprietarySerialIdentifier = "stuff" //TODO PIP missing field.
                        GlobalCountryCode = "TBD" //TODO TBD
                    }
                },
                ProductIdentification =
                {
                    PartnerProductIdentification =
                    {
                        GlobalPartnerClassificationCode = "End User",
                        ProprietaryProductIdentifier = lineItem.EndUserPartNumber, //TODO might be null
                        RevisionIdentifier =
                        {
                            FreeFormText = "ConsignmentOrProject" //TODO Either Or. Not sure yet.
                        }
                    }
                },
                QuantityInformation =
                {
                    AcceptedQuantity =
                    {
                        ProductQuantity = (int)lineItem.CompletedQuantity //TODO Rollup Transaction Qty.
                    },
                    ReceivedQuantity =
                    {
                        ProductQuantity = (int)lineItem.CompletedQuantity //TODO Dunno
                    }
                }
            };
            lines.Add(newLineItem);
        }

        return lines;
    }
}