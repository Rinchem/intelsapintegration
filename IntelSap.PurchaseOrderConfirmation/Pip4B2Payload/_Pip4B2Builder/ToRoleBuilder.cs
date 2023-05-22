using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class ToRoleBuilder
{
    public static ToRole Build() =>
        new()
        {
            PartnerRoleDescription =
            {
                ContactInformation =
                {
                    ContactName = new ContactName
                    {
                        FreeFormText = "Intel"
                    },
                    EmailAddress = "b2b.tech.support@intel.com",
                    TelephoneNumber =
                    {
                        CommunicationsNumber = "1-877-811-2574"
                    }
                },
                GlobalPartnerRoleClassificationCode = "Shipment Information User",
                PartnerDescription =
                {
                    BusinessDescription =
                    {
                        GlobalBusinessIdentifier = Configuration.IntelDuns,
                        GlobalSupplyChainCode = "Electronic Components"
                    },
                    GlobalPartnerClassificationCode = "Manufacturer"
                }
            }
        };
}