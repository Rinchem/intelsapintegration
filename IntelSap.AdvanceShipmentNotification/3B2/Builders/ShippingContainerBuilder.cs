using ChemStarWmsDataHelper.Models;
using IntelSap.AdvanceShipmentNotification._3B2.Models;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class ShippingContainerBuilder
{
    public static ShippingContainerItem Build(WmsOrderV1 order,
        WmsOrderInventoryTransactionV1 wmsOrderInventoryTransactionV1)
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