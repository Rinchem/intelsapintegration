using IntelSap.AdvanceShipmentNotification._3B2.Models;
using IntelSap.AdvanceShipmentNotification.Simple3B2Payload;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class ShipmentBuilder
{
    public static Shipment Build(bool isFinal3B2, Simple3B2 simple3B2) =>
        new()
        {
            GlobalCarrierCode = simple3B2.Info.GlobalCarrierCode,
            GlobalShippingServiceLevelCode = "Scheduled",
            NumberOfShippingContainers =
            {
                CountableAmount = 1
            },
            ReceivingPartner = ReceivingPartnerBuilder.Build(simple3B2.Info, isFinal3B2),
            TransportedBy =
            {
                PartnerDescription =
                {
                    BusinessDescription = new BusinessDescription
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
                ProprietaryReferenceIdentifier = simple3B2.Info.ProprietaryReferenceId
            },
            ShipmentTransportationEvent =
            {
                DateStamp = simple3B2.Info.ShipmentDate.ToString("yyyyMMddZ"),
                GlobalShipDateCode = "Shipped on This Date"
            },
            ShippingContainer =
            {
                // LineItems
                ShippingContainerItem = simple3B2
                    .LineItems
                    .Select(line => ShippingContainerBuilder.Build(isFinal3B2, line))
                    .ToList()
            }
        };
}