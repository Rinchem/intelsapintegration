using ChemStarWmsDataHelper.Models;
using IntelSap.AdvanceShipmentNotification._3B2.Models;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

/// <summary>
///     Header Info including shipping container data.
/// </summary>
public class AdvancedShipmentNotificationBuilder
{
    public static AdvancedShipmentNotification Build(
        WmsOrderV1 order, 
        List<WmsOrderInventoryTransactionV1> groupedLines)
    {
        var advancedShipmentNotification = new AdvancedShipmentNotification
        {
            BuyingPartner = BuyingPartnerBuilder.Build(),
            OriginatingPartner = OriginatingPartnerBuilder.Build(order),
            Shipment = ShipmentBuilder.Build(order, groupedLines),
            SellingPartner = SellingPartnerBuilder.Build()
        };

        return advancedShipmentNotification;
    }
}