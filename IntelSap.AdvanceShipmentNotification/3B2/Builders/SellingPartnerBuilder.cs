using IntelSap.AdvanceShipmentNotification._3B2.Models;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class SellingPartnerBuilder
{
    public static SellingPartner Build(bool isFinal3B2) =>
        new()
        {
            SoldBy =
            {
                PartnerDescription =
                {
                    BusinessDescription = BuyingPartnerDesc(isFinal3B2),
                    GlobalPartnerClassificationCode = "Manufacturer",
                    PhysicalLocation = null
                }
            }
        };

    /// <summary>
    /// Builds BusinessDescription section for both 3B2s.
    /// </summary>
    private static BusinessDescription BuyingPartnerDesc(bool isFinal3B2)
    {
        // Initial 3B2 [Goods Picked] uses blank description.
        if (!isFinal3B2) return new BusinessDescription();

        // Final 3B2 [Goods Issued]
        return new BusinessDescription
        {
            BusinessName = null,
            PartnerBusinessIdentification = new PartnerBusinessIdentification
            {
                ProprietaryDomainIdentifier = "production",
                ProprietaryBusinessIdentifier = "production"
            }
        };
    }
}