using IntelSap.AdvanceShipmentNotification._3B2.Models;
using IntelSap.AdvanceShipmentNotification.Simple3B2Payload;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class ShippingContainerBuilder
{
    public static ShippingContainerItem Build(bool isFinal3B2, Simple3B2LineItem simple3B2Line, int lineNumber)
    {
        var containerItem = new ShippingContainerItem
        {
            GlobalProductUnitOfMeasureCode = simple3B2Line.Info.UnitOfMeasure,
            IsContainsHazardousMaterial =
            {
                AffirmationIndicator = "No"
            },
            ProductIdentification =
            {
                PartnerProductIdentification =
                {
                    GlobalPartnerClassificationCode = "End User",
                    ProprietaryProductIdentifier = simple3B2Line.Info.ProprietaryProductIdentifier
                }
            },
            ShippedQuantity =
            {
                ProductQuantity = simple3B2Line.Quantity
            },
            DocumentSubLineLotShipReference = DocumentSubLineLotShipReferenceBuilder
                .BuildDocumentSubLineLotShipReference(isFinal3B2, simple3B2Line, lineNumber)
        };

        return containerItem;
    }
}