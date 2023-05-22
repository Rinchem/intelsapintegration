using IntelSap.AdvanceShipmentNotification._3B2.Models;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class FromRoleBuilder
{
    public static FromRole Build() =>
        new()
        {
            PartnerRoleDescription =
            {
                ContactInformation =
                {
                    ContactName =
                    {
                        FreeFormText = "Rinchem"
                    },
                    EmailAddress = Configuration.RinchemEmail,
                    TelephoneNumber = new TelephoneNumber
                    {
                        CommunicationsNumber = "1-480-785-0232"
                    }
                },
                GlobalPartnerRoleClassificationCode = "Shipper",
                PartnerDescription =
                {
                    BusinessDescription = new BusinessDescription
                    {
                        BusinessName = null,
                        GlobalBusinessIdentifier = Configuration.RinchemDunsNumber,
                        PartnerBusinessIdentification = null,
                        GlobalSupplyChainCode = "Electronic Components"
                    },
                    GlobalPartnerClassificationCode = "Warehouser",
                    PhysicalLocation = null
                }
            }
        };
}