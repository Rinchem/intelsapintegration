using IntelSapIntegration.AdvanceShipmentNotification.Pip.Models._3B2;

namespace IntelSapIntegration.AdvanceShipmentNotification.Pip.Builders;

public class ToRoleBuilder
{
    public static ToRole Build() =>
        new()
        {
            PartnerRoleDescription =
            {
                ContactInformation =
                {
                    ContactName =
                    {
                        FreeFormText = "Intel"
                    },
                    EmailAddress = "IntelEmailAddress",
                    TelephoneNumber =
                    {
                        CommunicationsNumber = 123 //TODO Intel Telephone Number
                    }
                },
                GlobalPartnerRoleClassificationCode = "Shipment Requester",
                PartnerDescription =
                {
                    BusinessDescription =
                    {
                        GlobalBusinessIdentifier = Configuration.IntelDunsNumber
                    },
                    GlobalPartnerClassificationCode = "Manufacturer"
                }
            }
        };
}