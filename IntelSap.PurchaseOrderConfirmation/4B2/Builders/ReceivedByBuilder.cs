using ChemStarWmsDataHelper.Models;
using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class ReceivedByBuilder
{
    public static ReceivedBy Build(WmsOrderV1 wmsOrder) =>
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
                    GlobalLocationIdentifier =
                        Configuration.RinchemDuns + wmsOrder
                            .ShipToWarehouseCode, //TODO 3PL Corp Duns# + Alias Tables on ShipToWarehouseCode.
                    PartnerLocationIdentification = new List<PartnerLocationIdentification>
                    {
                        new()
                        {
                            ProprietaryDomainIdentifier = "Plant",
                            ProprietaryIdentifierAuthority = "Intel",
                            ProprietaryLocationIdentifier = "CLIENTONLYDB" //TODO pull from client only DB
                        },
                        new()
                        {
                            ProprietaryDomainIdentifier = "Storage Location",
                            ProprietaryIdentifierAuthority = "Intel",
                            ProprietaryLocationIdentifier = "RM01" //TODO lookup based on IPN sent on 3A13
                        }
                    }
                }
            }
        };
}