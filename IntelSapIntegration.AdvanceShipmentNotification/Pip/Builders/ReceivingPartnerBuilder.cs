using ChemStarWmsDataHelper.Models;
using IntelSap.Common;
using IntelSapIntegration.AdvanceShipmentNotification.Pip.Models._3B2;

namespace IntelSapIntegration.AdvanceShipmentNotification.Pip.Builders;

public class ReceivingPartnerBuilder
{
    public static ReceivingPartner Build(WmsOrderV1 order)
    {
        var shipFromWarehouseCode = order.ShipFromWarehouseCode;
        var proprietaryLocationId =
            AliasMapping.CheckTable(shipFromWarehouseCode, Configuration.ProprietaryLocationIdTable,
                true);

        return new ReceivingPartner
        {
            ShipTo =
            {
                PartnerDescription =
                {
                    GlobalPartnerClassificationCode = "End User",
                    BusinessDescription =
                    {
                        BusinessName =
                        {
                            FreeFormText = "N/A" // TODO dunno.
                        }
                    },
                    PhysicalLocation =
                    {
                        PartnerLocationIdentification =
                        {
                            GetPartnerLocationIdentificationForPlant(proprietaryLocationId),
                            //TODO This might change, scope still under discussion.
                            GetPartnerLocationIdentificationForStorageLocation("RM01")
                        }
                    }
                }
            }
        };
    }

    private static PartnerLocationIdentification GetPartnerLocationIdentificationForStorageLocation(
        string? storageLocationId) =>
        new()
        {
            ProprietaryDomainIdentifier = "Storage Location",
            ProprietaryIdentifierAuthority = "Intel",
            ProprietaryLocationIdentifier = storageLocationId
        };

    private static PartnerLocationIdentification
        GetPartnerLocationIdentificationForPlant(string? proprietaryLocationId) =>
        new()
        {
            ProprietaryDomainIdentifier = "Plant",
            ProprietaryIdentifierAuthority = "Intel",
            ProprietaryLocationIdentifier = proprietaryLocationId
        };
}