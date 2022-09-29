using ChemStarWmsDataHelper.Models;
using IntelSapIntegration.AdvanceShipmentNotification.Pip.Models._3B2;

namespace IntelSapIntegration.AdvanceShipmentNotification.Pip.Builders;

public class ShippingContainerBuilder
{
    public static ShippingContainerItem Build(WmsOrderV1 _order)
    {
        var containerItem = new ShippingContainerItem
        {
            GlobalProductUnitOfMeasureCode = "UOM",
            IsContainsHazardousMaterial =
            {
                AffirmationIndicator = "No"
            },
            ProductIdentification =
            {
                PartnerProductIdentification =
                {
                    GlobalPartnerClassificationCode = "End User",
                    ProprietaryProductIdentifier = "123" //TODO Intel Material #
                }
            },
            ShippedQuantity =
            {
                ProductQuantity = 1 //TODO Total ShippedQty for the Order.
            },
            DocumentSubLineLotShipReference =
            {
                GlobalDocumentReferenceTypeCode = "", //TODO Replenishment Order, Delivery Note, or Fulfillment Order?
                ProprietaryDocumentIdentifier = 1, //TODO Reservation# or DeliveryNote# or Fulfillment Order#
                LineNumber = 1, //TODO line#?
                LotShipReference =
                {
                    LotIdentification =
                    {
                        PrimaryLotIdentifier =
                        {
                            ProprietaryReferenceIdentifier = "123" // TODO Batch Number.
                        }
                    },
                    LotQuantity =
                    {
                        GlobalLotQuantityClassificationCode = "Ship",
                        GlobalProductUnitOfMeasureCode = "UOM",
                        ProductQuantity = 1 //TODO Shipped Batch Quantity
                    }
                },
                ShippedLotQuantity =
                {
                    ProductQuantity = 1 //TODO ShippedBatchQuantity.
                }
            }
        };

        return containerItem;
    }
}