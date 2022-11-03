using IntelSap.AdvanceShipmentNotification._3B2.Models;
using IntelSap.AdvanceShipmentNotification.Simple3B2Payload;

namespace IntelSap.AdvanceShipmentNotification._3B2.Builders;

public class ReceivingPartnerBuilder
{
    public static ReceivingPartner Build(Simple3B2Info simple3B2Info, bool isFinal3B2) =>
        new()
        {
            ShipTo =
            {
                PartnerDescription =
                {
                    BusinessDescription = new BusinessDescription
                    { 
                        BusinessName = null,
                        PartnerBusinessIdentification = null
                    },
                    ContactInformation = new ContactInformation
                    {
                        ContactName = new ContactName
                        {   // Final 3B2 set this field to OrderId.
                            FreeFormText = isFinal3B2 ? simple3B2Info.OrderId : simple3B2Info.ProprietaryReferenceId
                        },
                        EmailAddress = Configuration.RinchemEmail
                    },
                    GlobalPartnerClassificationCode = "End User",
                    PhysicalLocation = new PhysicalLocation
                    {
                        PartnerLocationIdentification =
                        {
                            GetPartnerLocationIdentificationForPlant(simple3B2Info.IntelPlantCode),
                            GetPartnerLocationIdentificationForStorageLocation(simple3B2Info.StorageLocation),
                            GetPartnerLocationIdentificationForCostCenter(simple3B2Info.CostCode)
                        }
                    }
                }
            }
        };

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

    private static PartnerLocationIdentification
        GetPartnerLocationIdentificationForCostCenter(string? costCode) =>
        new()
        {
            ProprietaryDomainIdentifier = "Cost Center",
            ProprietaryIdentifierAuthority = "Intel",
            ProprietaryLocationIdentifier = costCode
        };
}