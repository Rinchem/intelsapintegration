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
                    // To Role Contact Info.
                    EmailAddress = "Intel Email Address",
                    TelephoneNumber =
                    {
                        CommunicationsNumber = "123" // Todo Intel Phone #
                    }
                },
                GlobalPartnerRoleClassificationCode = "Shipment Information User",
                PartnerDescription =
                {
                    BusinessDescription =
                    {
                        GlobalBusinessIdentifier = 123,
                        GlobalSupplyChainCode = "Electronic Components" // TODO Intel DUNS #
                    },
                    GlobalPartnerClassificationCode = "Manufacturer"
                }
            }
        };
}