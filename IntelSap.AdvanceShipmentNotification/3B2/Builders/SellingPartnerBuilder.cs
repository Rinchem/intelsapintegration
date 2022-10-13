using IntelSap.AdvanceShipmentNotification._3B2.Models;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class SellingPartnerBuilder
{
    public static SellingPartner Build() =>
        new()
        {
            SoldBy =
            {
                PartnerDescription =
                {
                    BusinessDescription =
                    {
                        BusinessName = null,
                        PartnerBusinessIdentification = null
                    },
                    GlobalPartnerClassificationCode = "Manufacturer",
                    PhysicalLocation = null
                }
            }
        };
}