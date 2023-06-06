using IntelSap.AdvanceShipmentNotification._3B2.Models;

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
                    EmailAddress = "b2b.tech.support@intel.com",
                    TelephoneNumber = new TelephoneNumber
                    {
                        CommunicationsNumber = "1-877-811-2574"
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