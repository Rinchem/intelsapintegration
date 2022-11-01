using IntelSap.AdvanceShipmentNotification._3B2.Models;
using IntelSap.AdvanceShipmentNotification.Simple3B2Payload;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class OriginatingPartnerBuilder
{
    public static OriginatingPartner Build(Simple3B2Info simple3B2Info) =>
        // Originating Partner -> Physical Location
        new()
        {
            ShipFrom = new ShipFrom
            {
                PartnerDescription =
                {
                    BusinessDescription = new BusinessDescription
                    {
                        BusinessName = new BusinessName
                        {
                            FreeFormText = "Rinchem"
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
                        GlobalLocationIdentifier = Configuration.RinchemDunsNumber + simple3B2Info.IntelPlantCode,
                        PartnerLocationIdentification =
                        {
                            GetPartnerLocationIdentificationForPlant(simple3B2Info.IntelPlantCode),
                            GetPartnerLocationIdentificationForStorageLocation(simple3B2Info.StorageLocation)
                        }
                    }
                }
            }
        };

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