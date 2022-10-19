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
                        CommunicationsNumber = ""
                    },
                    EmailAddress = "TE Contact Email"
                },
                GlobalPartnerRoleClassificationCode = "Consignee",
                PartnerDescription =
                {
                    BusinessDescription =
                    {
                        GlobalBusinessIdentifier = 123, // TE DUNS # TODO
                        GlobalSupplyChainCode = "Electronic Components"
                    },
                    GlobalPartnerClassificationCode = "Distributor"
                }
            }
        };
}