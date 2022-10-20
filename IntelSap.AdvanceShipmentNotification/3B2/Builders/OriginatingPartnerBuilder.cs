using ChemStarWmsDataHelper.Models;
using IntelSap.AdvanceShipmentNotification._3B2.Models;
using IntelSap.Common;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class OriginatingPartnerBuilder
{
    public static OriginatingPartner Build(WmsOrderV1 order)
    {
        // Originating Partner -> Physical Location
        var shipToName = order.ShipToName;
        var intelPlantCode = AliasMapping.CheckTable(shipToName, Configuration.IntelPlantCodeTable, true);
        var shipFromWarehouseCode = order.ShipFromWarehouseCode;
        var proprietaryLocationId = AliasMapping.CheckTable(shipFromWarehouseCode, Configuration.ProprietaryLocationIdTable, true);

        return new OriginatingPartner
        {
            ShipFrom = new ShipFrom
            {
                PartnerDescription =
                {
                    BusinessDescription =
                    {
                        BusinessName = new BusinessName
                        {
                            FreeFormText = ""
                        },
                        GlobalBusinessIdentifier = Configuration.RinchemDunsNumber,
                        PartnerBusinessIdentification = new PartnerBusinessIdentification
                        {
                            ProprietaryBusinessIdentifier = "201",
                            ProprietaryDomainIdentifier = "Movement Type",
                            ProprietaryIdentifierAuthority = "Intel"
                        }
                    },
                    GlobalPartnerClassificationCode = "Warehouser",
                    PhysicalLocation = new PhysicalLocation
                    {
                        GlobalLocationIdentifier = Configuration.RinchemDunsNumber + intelPlantCode,
                        PartnerLocationIdentification =
                        {
                            GetPartnerLocationIdentificationForPlant(proprietaryLocationId),//TODO placeholder table
                            //TODO This might change, scope still under discussion.
                            GetPartnerLocationIdentificationForStorageLocation("RM01")
                        }
                    }
                }
            }
        };
    }

    private static PartnerLocationIdentification GetPartnerLocationIdentificationForStorageLocation(
        string? storageLocation)
    {
        PartnerLocationIdentification partnerLocation2 = new()
        {
            ProprietaryDomainIdentifier = "Storage Location",
            ProprietaryIdentifierAuthority = "Intel",
            ProprietaryLocationIdentifier = storageLocation
        };
        return partnerLocation2;
    }

    private static PartnerLocationIdentification GetPartnerLocationIdentificationForPlant(string? proprietaryLocationId)
    {
        PartnerLocationIdentification partnerLocation1 = new()
        {
            ProprietaryDomainIdentifier = "Plant",
            ProprietaryIdentifierAuthority = "Intel",
            ProprietaryLocationIdentifier = proprietaryLocationId
        };
        return partnerLocation1;
    }
}