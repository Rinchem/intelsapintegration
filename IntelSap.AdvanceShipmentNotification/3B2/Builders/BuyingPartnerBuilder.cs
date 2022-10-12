using IntelSap.AdvanceShipmentNotification._3B2.Models;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class BuyingPartnerBuilder
{
    public static BuyingPartner Build() =>
        new()
        {
            PurchasedBy =
            {
                PartnerDescription =
                {
                    GlobalPartnerClassificationCode = "End User"
                }
            }
        };
}