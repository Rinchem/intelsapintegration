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
                        FreeFormText = "3PL Contact Name"
                    },
                    EmailAddress = "3PL Email Address",
                    TelephoneNumber =
                    {
                        CommunicationsNumber = 12345 //TODO 3PL Tele #
                    }
                },
                GlobalPartnerRoleClassificationCode = "Shipper",
                PartnerDescription =
                {
                    BusinessDescription =
                    {
                        GlobalBusinessIdentifier = Configuration.RinchemDunsNumber,
                        GlobalSupplyChainCode = "Electronic Components"
                    },
                    GlobalPartnerClassificationCode = "Warehouser"
                }
            }
        };
}