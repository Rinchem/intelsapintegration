using IntelSap.AdvanceShipmentNotification._3B2.Models;
using IntelSap.AdvanceShipmentNotification.Simple3B2Payload;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class ShipmentBuilder
{
    public static Shipment Build(bool isFinal3B2, Simple3B2 simple3B2) =>
        new()
        {
            GlobalCarrierCode = simple3B2.Info.GlobalCarrierCode ?? "",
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
                ShippingContainerItem = BuildShippingContainerItems(isFinal3B2, simple3B2)
            }
        };

    public static List<ShippingContainerItem> BuildShippingContainerItems(bool isFinal3B2, Simple3B2 simple3B2)
    {
        //Generate a new line item instead of using the WMS line number
        //this is done to account for the case where a single order sends 2 reservations
        //due to multiple cost codes selected.
        //Intel needs the line sequence to start from 1 and go up incrementally
        var lineNumber = 0;
        return simple3B2
            .LineItems
            .OrderBy(line => line.Info.LineNumber)
            .ThenBy(line => line.Info.LotNumber)
            .Select(line => ShippingContainerBuilder.Build(isFinal3B2, line, ++lineNumber))
            .ToList();
    }
}