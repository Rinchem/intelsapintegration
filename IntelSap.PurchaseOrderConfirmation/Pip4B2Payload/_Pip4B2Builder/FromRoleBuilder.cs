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
                        FreeFormText = "Rinchem"
                    },
                    TelephoneNumber =
                    {
                        CommunicationsNumber = "1-480-785-0232"
                    },
                    EmailAddress = "chem-star_team@rinchem.com"
                },
                GlobalPartnerRoleClassificationCode = "Consignee",
                PartnerDescription =
                {
                    BusinessDescription =
                    {
                        GlobalBusinessIdentifier = Configuration.RinchemDuns,
                        GlobalSupplyChainCode = "Electronic Components"
                    },
                    GlobalPartnerClassificationCode = "Distributor"
                }
            }
        };
}