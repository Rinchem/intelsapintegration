using ChemStarWmsDataHelper.Models;
using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class TransportedByBuilder
{
    public static TransportedBy Build(WmsOrderV1 wmsOrder) =>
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
                            ProprietaryBusinessIdentifier = wmsOrder.CarrierService, //TODO ALIAS table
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