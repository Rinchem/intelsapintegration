using IntelSap.AdvanceShipmentNotification._3B2.Models;
using IntelSap.AdvanceShipmentNotification.Simple3B2Payload;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

/// <summary>
///     Info Info including shipping container data.
/// </summary>
public class AdvancedShipmentNotificationBuilder
{
    public static AdvancedShipmentNotification Build(bool isFinal3B2, Simple3B2 simple3B2)
    {
        var advancedShipmentNotification = new AdvancedShipmentNotification
        {
            BuyingPartner = BuyingPartnerBuilder.Build(isFinal3B2),
            OriginatingPartner = OriginatingPartnerBuilder.Build(simple3B2.Info),
            Shipment = ShipmentBuilder.Build(isFinal3B2, simple3B2),
            SellingPartner = SellingPartnerBuilder.Build(isFinal3B2)
        };

        return advancedShipmentNotification;
    }
}