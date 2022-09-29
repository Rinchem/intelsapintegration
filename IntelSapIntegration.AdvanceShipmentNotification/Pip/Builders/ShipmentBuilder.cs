using ChemStarWmsDataHelper.Models;
using IntelSapIntegration.AdvanceShipmentNotification.Pip.Models._3B2;

namespace IntelSapIntegration.AdvanceShipmentNotification.Pip.Builders;

public class ShipmentBuilder
{
    public static Shipment Build(WmsOrderV1 order) =>
        new Shipment
        {
            GlobalCarrierCode = "RCHM", //TODO Might need to bring new field in to the WmsOrders object.
            GlobalShippingServiceLevelCode = "Scheduled",
            NumberOfShippingContainers =
            {
                CountableAmount = 1
            },
            ReceivingPartner = ReceivingPartnerBuilder.Build(order),
            TransportedBy =
            {
                PartnerDescription =
                {
                    GlobalPartnerClassificationCode = "Carrier"
                }
            },
            ShipmentIdentifier =
            {
                //TODO - Cannot find Shipment.ShipmentChangeReason?
                ProprietaryReferenceIdentifier = order.Name //TODO On Second 3B2 - This is Intel Reservation#.
            },
            ShipmentTransportationEvent =
            {
                DateStamp = DateTime.Now.ToString("yyyy-mm-dd"), //TODO Shipment Date. Needs formatting.
                GlobalShipDateCode = "Shipped on This Date." // TODO - Do they want actual date?
            },
            ShippingContainer =
            {
                // LineItems
                ShippingContainerItem =
                {
                    ShippingContainerBuilder.Build(order)
                }
            }
        };
}