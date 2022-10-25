using ChemStarWmsDataHelper.Models;
using IntelSap.AdvanceShipmentNotification._3B2.Models;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class ShipmentBuilder
{
    public static Shipment Build(bool isFinal3B2, WmsOrderV1 order,
        List<WmsOrderInventoryTransactionV1> groupedLines) =>
        new()
        {
            GlobalCarrierCode = Configuration
                .CarrierServiceTable
                .GetAliasValueOrRawValue(order.CarrierService)!,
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
                //TODO - Cannot find Shipment.ShipmentChangeReason? // might need to store and retrieve from 3B12R
                ProprietaryReferenceIdentifier = order.Name //TODO On Second 3B2 - This is Intel Reservation#.
            },
            ShipmentTransportationEvent =
            {
                DateStamp = DateTime.Now.ToString("yyyyMMddZ"),
                GlobalShipDateCode = "Shipped on This Date"
            },
            ShippingContainer =
            {
                // LineItems
                ShippingContainerItem = groupedLines
                    .Select(line => ShippingContainerBuilder.Build(order, line))
                    .ToList()
            }
        };
}