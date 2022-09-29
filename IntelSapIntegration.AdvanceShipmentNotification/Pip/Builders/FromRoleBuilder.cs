using IntelSapIntegration.AdvanceShipmentNotification.Pip.Models._3B2;

namespace IntelSapIntegration.AdvanceShipmentNotification.Pip.Builders;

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