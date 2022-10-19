using ChemStarWmsDataHelper.Models;
using IntelSap.AdvanceShipmentNotification._3B2.Models;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

/// <summary>
///     Header Info including shipping container data.
/// </summary>
public class AdvancedShipmentNotificationBuilder
{
    public static AdvancedShipmentNotification Build(WmsOrderV1 _order)
    {
        var advancedShipmentNotification = new AdvancedShipmentNotification
        {
            BuyingPartner = BuyingPartnerBuilder.Build(),
            OriginatingPartner = OriginatingPartnerBuilder.Build(_order),
            Shipment = ShipmentBuilder.Build(_order),
            SellingPartner = SellingPartnerBuilder.Build()
        };

        return advancedShipmentNotification;
    }
}