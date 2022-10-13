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
                    GlobalBusinessIdentifier = 123 // 3PL Corporate DUNS # TODO
                },
                GlobalPartnerClassificationCode = "Distributor",
                PhysicalLocation =
                {
                    GlobalLocationIdentifier =
                        123 + wmsOrder
                            .ShipToWarehouseCode, //TODO 3PL Corp Duns# + Alias Tables on ShipToWarehouseCode.
                    PartnerLocationIdentification = new List<PartnerLocationIdentification>
                    {
                        new()
                        {
                            ProprietaryDomainIdentifier = "Plant",
                            ProprietaryIdentifierAuthority = "Intel",
                            ProprietaryLocationIdentifier =
                                123 + wmsOrder
                                    .ShipToWarehouseCode //TODO ReceivingPlantCode + Alias Table on ShipToWarehouseCode.
                        },
                        new()
                        {
                            ProprietaryDomainIdentifier = "Storage Location",
                            ProprietaryIdentifierAuthority = "Intel",
                            ProprietaryLocationIdentifier = "TBD" //TODO lookup based on lot sent on 3A13
                        }
                    }
                }
            }
        };
}