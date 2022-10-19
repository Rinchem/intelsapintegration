using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class ReceivedByBuilder
{
    public static ReceivedBy Build(Simple4B2 simple4B2) =>
        new()
        {
            PartnerDescription =
            {
                BusinessDescription =
                {
                    GlobalBusinessIdentifier = Configuration.RinchemDuns
                },
                GlobalPartnerClassificationCode = "Distributor",
                PhysicalLocation = new PhysicalLocation
                {
                    GlobalLocationIdentifier = simple4B2.Header.ReceivedByLocationIdentifier,
                    PartnerLocationIdentification = new List<PartnerLocationIdentification>
                    {
                        new()
                        {
                            ProprietaryDomainIdentifier = "Plant",
                            ProprietaryIdentifierAuthority = "Intel",
                            ProprietaryLocationIdentifier = simple4B2.Header.PlantCode
                        },
                        new()
                        {
                            ProprietaryDomainIdentifier = "Storage Location",
                            ProprietaryIdentifierAuthority = "Intel",
                            ProprietaryLocationIdentifier = simple4B2.Header.StorageLocation
                        }
                    }
                }
            }
        };
}