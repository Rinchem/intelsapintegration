using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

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
                        FreeFormText = "TE Contact Name"
                    },
                    TelephoneNumber =
                    {
                        CommunicationsNumber = "TE Phone"
                    },
                    EmailAddress = "TE Contact Email"
                },
                GlobalPartnerRoleClassificationCode = "Consignee",
                PartnerDescription =
                {
                    BusinessDescription =
                    {
                        GlobalBusinessIdentifier = "TE DUNS Number",
                        GlobalSupplyChainCode = "Electronic Components"
                    },
                    GlobalPartnerClassificationCode = "Distributor"
                }
            }
        };
}