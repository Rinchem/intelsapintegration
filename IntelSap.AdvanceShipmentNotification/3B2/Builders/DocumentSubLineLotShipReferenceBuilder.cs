using IntelSap.AdvanceShipmentNotification._3B2.Models;
using IntelSap.AdvanceShipmentNotification.Simple3B2Payload;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class DocumentSubLineLotShipReferenceBuilder
{
    public static List<DocumentSubLineLotShipReference> BuildDocumentSubLineLotShipReference(
        bool isFinal3B2,
        Simple3B2LineItem simple3B2Line
    )
    {
        return simple3B2Line.SubLineItems.Select(simple3B2SubLine => new DocumentSubLineLotShipReference
        {
            GlobalDocumentReferenceTypeCode = simple3B2SubLine.Info.GlobalDocumentReferenceTypeCode,
            ProprietaryDocumentIdentifier =
                simple3B2SubLine.Info.Simple3B2LineItemInfo.Simple3B2Info.ProprietaryReferenceId,
            LineNumber = simple3B2SubLine.Info.LineNumber,
            LotShipReference =
            {
                LotIdentification =
                {
                    PrimaryLotIdentifier =
                    {
                        ProprietaryReferenceIdentifier = simple3B2SubLine.Info.LotNumber
                    }
                },
                LotQuantity =
                {
                    GlobalLotQuantityClassificationCode = isFinal3B2 ? "Ship" : "Scheduled",
                    GlobalProductUnitOfMeasureCode = simple3B2Line.Info.UnitOfMeasure,
                    ProductQuantity = simple3B2SubLine.Quantity
                }
            },
            ShippedLotQuantity =
            {
                ProductQuantity = simple3B2SubLine.Quantity
            }
        }).ToList();
    }
}