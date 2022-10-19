using ChemStarWmsDataHelper.Models;
using IntelSap.AdvanceShipmentNotification._3B2.Models;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class ShipmentBuilder
{
    public static Shipment Build(WmsOrderV1 order, List<WmsOrderInventoryTransactionV1> groupedLines) =>
        new()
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
                    BusinessDescription =
                    {
                        BusinessName = null,
                        PartnerBusinessIdentification = null
                    },
                    GlobalPartnerClassificationCode = "Carrier",
                    PhysicalLocation = null
                }
            },
            ShipmentIdentifier =
            {
                //TODO - Cannot find Shipment.ShipmentChangeReason?
                ProprietaryReferenceIdentifier = order.Name //TODO On Second 3B2 - This is Intel Reservation#.
            },
            ShipmentTransportationEvent =
            {
                DateStamp = DateTime.Now.ToString("yyyymmddz"),
                GlobalShipDateCode = "Shipped on This Date."
            },
            ShippingContainer =
            {
                // LineItems
                // ShippingContainerItem = groupedLines
                //     .Select(line => ShippingContainerBuilder.Build(order, line))
                //     .ToList()
            }
        };
}