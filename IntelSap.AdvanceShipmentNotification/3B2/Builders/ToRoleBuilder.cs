using IntelSap.AdvanceShipmentNotification._3B2.Models;
using IntelSap.AdvanceShipmentNotification;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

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
                        BusinessName = null,
                        GlobalBusinessIdentifier = Configuration.IntelDunsNumber,
                        PartnerBusinessIdentification = null
                    },
                    GlobalPartnerClassificationCode = "Manufacturer",
                    PhysicalLocation = null
                }
            }
        };
}