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
                    BusinessDescription =
                    {
                        BusinessName = null,
                        PartnerBusinessIdentification = null
                    },
                    GlobalPartnerClassificationCode = "End User",
                    PhysicalLocation = null
                }
            }
        };
}