using IntelSapIntegration.AdvanceShipmentNotification.Pip.Models._3B2;

namespace IntelSapIntegration.AdvanceShipmentNotification.Pip.Builders;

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