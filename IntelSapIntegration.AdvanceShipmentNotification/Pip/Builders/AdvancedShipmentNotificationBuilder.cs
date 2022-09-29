using ChemStarWmsDataHelper.Models;
using IntelSapIntegration.AdvanceShipmentNotification.Pip.Models._3B2;

namespace IntelSapIntegration.AdvanceShipmentNotification.Pip.Builders;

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