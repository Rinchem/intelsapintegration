using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class TransportedByBuilder
{
    public static TransportedBy Build(Simple4B2Header simple4B2Header) =>
        new()
        {
            PartnerCompanyDescription =
            {
                // Transported By Global Id Code.
                GlobalPartnerClassificationCode = "Carrier",
                BusinessDescription =
                {
                    // Add entries to receipt.
                    PartnerBusinessIdentification = new List<PartnerBusinessIdentification>
                    {
                        new()
                        {
                            ProprietaryBusinessIdentifier = simple4B2Header.TransportedByBusinessIdentifier,
                            ProprietaryDomainIdentifier = "SCAC"
                        },
                        new()
                        {
                            ProprietaryBusinessIdentifier = "Standard Service",
                            ProprietaryDomainIdentifier = "Service Level"
                        }
                    }
                }
            }
        };
}