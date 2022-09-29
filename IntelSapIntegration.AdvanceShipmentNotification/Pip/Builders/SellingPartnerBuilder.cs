using IntelSapIntegration.AdvanceShipmentNotification.Pip.Models._3B2;

namespace IntelSapIntegration.AdvanceShipmentNotification.Pip.Builders;

public class SellingPartnerBuilder
{
    public static SellingPartner Build() =>
        new()
        {
            SoldBy =
            {
                PartnerDescription =
                {
                    GlobalPartnerClassificationCode = "Manufacturer"
                }
            }
        };
}