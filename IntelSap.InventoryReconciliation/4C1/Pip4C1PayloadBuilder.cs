using System.Globalization;
using ChemStarCommon.Exceptions;
using IntelSap.InventoryReconciliation._4C1.Models;
using IntelSap.InventoryReconciliation.Domain;
using Serilog;

namespace IntelSap.InventoryReconciliation._4C1;

internal static class Pip4C1PayloadBuilder
{
    private record PayloadBuildData(List<InventoryEntity> Inventory,
        Models.InventoryReconciliation Payload);

    /// <param name="inventory">Inventory data to be used in a 4C1 pip.</param>
    /// <returns>An xml 4C1 payload in object format.</returns>
    /// <exception cref="ChemStarTechnicalException"></exception>
    public static Models.InventoryReconciliation BuildPayload(this List<InventoryEntity> inventory)
    {
        try
        {
            Log.Debug("Building payload from inventory data.");
            return new PayloadBuildData(inventory, new Models.InventoryReconciliation())
                .ConfigureHeaderInfo()
                .ConfigureLineItems()
                .ConfigureFooterInfo()
                .Payload;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to build payload from inventory data.", e);
        }
    }

    private static PayloadBuildData ConfigureHeaderInfo(this PayloadBuildData payloadBuildData)
    {
        var (inventory, pip) = payloadBuildData;

        pip.FromRole.PartnerRoleDescription = new PartnerRoleDescription
        {
            ContactInformation =
            {
                ContactName = {FreeFormText = Configuration.RinchemContactName},
                EmailAddress = Configuration.RinchemEmailAddress,
                TelephoneNumber = {CommunicationsNumber = Configuration.RinchemTelephoneNumber}
            },
            GlobalPartnerRoleClassificationCode =
                Configuration.FromGlobalPartnerRoleClassificationCode,
            PartnerDescription =
            {
                BusinessDescription =
                {
                    GlobalBusinessIdentifier = Configuration.RinchemDuns,
                    GlobalSupplyChainCode = Configuration.FromGlobalSupplyChainCode
                },
                GlobalPartnerClassificationCode = Configuration.FromGlobalPartnerClassificationCode
            }
        };
        pip.GlobalDocumentFunctionCode = Configuration.GlobalDocumentFunctionCode;

        return new PayloadBuildData(inventory, pip);
    }

    private static PayloadBuildData ConfigureLineItems(this PayloadBuildData payloadBuildData)
    {
        var (inventory, pip) = payloadBuildData;

        var lineItems = inventory.Select(i =>
            new InventoryReportLineItem
            {
                GlobalProductUnitOfMeasureCode = i.GlobalProductionUnitOfMeasureCode,
                InventoryLocation =
                {
                    LineItemPartnerDescription =
                    {
                        LineItemBusinessDescription =
                        {
                            PartnerBusinessIdentification = new List<PartnerBusinessIdentification>
                            {
                                new()
                                {
                                    ProprietaryBusinessIdentifier =
                                        i.ProprietaryBusinessIdentifier.Plant,
                                    ProprietaryDomainIdentifier = Configuration
                                        .InventoryProprietaryDomainIdentifier1,
                                    ProprietaryIdentifierAuthority = Configuration
                                        .InventoryProprietaryIdentifierAuthority
                                },
                                new()
                                {
                                    ProprietaryBusinessIdentifier =
                                        i.ProprietaryBusinessIdentifier.StorageLocation,
                                    ProprietaryDomainIdentifier = Configuration
                                        .InventoryProprietaryDomainIdentifier2,
                                    ProprietaryIdentifierAuthority = Configuration
                                        .InventoryProprietaryIdentifierAuthority
                                }
                            }
                        },
                        GlobalPartnerClassificationCode =
                            Configuration.FromGlobalPartnerClassificationCode,
                        PhysicalLocation = new PhysicalLocation
                        {
                            PartnerLocationIdentification = null
                        }
                    }
                },
                InventoryProductQuantity =
                {
                    GlobalInventoryCode = i.GlobalInventoryCode,
                    InventoryItemIdentification =
                    {
                        ProprietaryLotIdentifier = i.ProprietaryLotIdentifier,
                        SerialNumberIdentification =
                        {
                            ProprietarySerialIdentifier = i.ProprietarySerialIdentifier
                        }
                    },
                    ProductQuantity = (int) i.ProductQuantity
                },
                ProductIdentification =
                {
                    PartnerProductIdentification =
                    {
                        GlobalPartnerClassificationCode =
                            Configuration.InventoryGlobalPartnerClassificationCode,
                        ProprietaryProductIdentifier = i.ProprietaryProductIdentifier,
                        RevisionIdentifier = {FreeFormText = i.RevisionIdentifier}
                    }
                }
            }
        ).ToList();

        pip.InventoryReport = new InventoryReport
        {
            InventoryReportDateTime = new InventoryReportDateTime
            {
                DateTimeStamp =
                    DateTime.UtcNow.ToString("yyyyMMddThhmmss.fffZ", CultureInfo.InvariantCulture)
            },
            InventoryReportLineItem = lineItems
        };

        return new PayloadBuildData(inventory, pip);
    }

    private static PayloadBuildData ConfigureFooterInfo(this PayloadBuildData payloadBuildData)
    {
        var (inventory, pip) = payloadBuildData;

        pip.ThisDocumentGenerationDateTime = new ThisDocumentGenerationDateTime
        {
            DateTimeStamp =
                DateTime.Now.ToString("yyyyMMddThhmmss.fffZ", CultureInfo.InvariantCulture)
        };

        pip.ThisDocumentIdentifier = new ThisDocumentIdentifier
        {
            ProprietaryDocumentIdentifier = "3PL_DM_InvRecon_" + DateTime.Now.Ticks
        };

        pip.ToRole.PartnerRoleDescription = new PartnerRoleDescription
        {
            ContactInformation =
            {
                ContactName = {FreeFormText = Configuration.ToContactName},
                EmailAddress = Configuration.IntelEmailAddress,
                TelephoneNumber = {CommunicationsNumber = Configuration.IntelTelephoneNumber}
            },
            GlobalPartnerRoleClassificationCode =
                Configuration.ToGlobalPartnerRoleClassificationCode,
            PartnerDescription =
            {
                BusinessDescription =
                {
                    GlobalBusinessIdentifier = Configuration.IntelDuns,
                    GlobalSupplyChainCode = Configuration.ToGlobalSupplyChainCode
                },
                GlobalPartnerClassificationCode = Configuration.ToGlobalPartnerClassificationCode
            }
        };
        return new PayloadBuildData(inventory, pip);
    }
}