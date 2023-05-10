using ChemStarCommon.Encryption;
using ChemStarCommon.Exceptions;
using IntelSap.Common;
using IntelSap.InventoryReconciliation.Domain;
using Microsoft.Extensions.Configuration;

namespace IntelSap.InventoryReconciliation;

internal class Configuration
{
    public static IConfigurationRoot Config = Decryptor.DecryptSettingsAndLoad("IntelSap4C1AppSettings").Result;

    public static readonly string? Environment =
        System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Logging
    public static readonly string? LogsFilePath = Config["Configuration:LogsFilePath"];
    public static readonly string? DebugLogsFilePath = Config["Configuration:DebugLogsFilePath"];
    public static readonly int TimerInterval = Convert.ToInt32(Config["Configuration:TimerInterval"]);

    // Email
    public static readonly IConfigurationSection EmailOptions = Config.GetSection("EmailOptions");

    // RosettaNet
    public static readonly IConfigurationSection RosettaNetOptions =
        Config.GetSection("RosettaNetOptions");

    // Alias Tables
    public static readonly IConfigurationSection WarehouseAliases =
        Config.GetSection("Aliases:Warehouse");

    public static readonly IConfigurationSection HoldCodeAliases =
        Config.GetSection("Aliases:HoldCode");

    public static readonly AliasObjectTable<ProductAliasOptions> ProductAliasTable =
        new(Config.GetSection("Aliases:ProductAliases"), section => new ProductAliasOptions
        {
            StorageLocation = section["StorageLocation"]
                              ?? throw new ChemStarTechnicalException(
                                  "StorageLocation is null in configuration."),
            IntelUom = section["IntelUom"]
                       ?? throw new ChemStarTechnicalException(
                           "IntelUom is null in configuration."),
            IntelUomConversionFactor = int.Parse(
                section["IntelUomConversionFactor"]
                ?? throw new ChemStarTechnicalException(
                    "IntelUomConversionFactor is null in configuration.")
            )
        });

    // Database
    public static readonly string WmsConnectionString =
        Config["WmsServerOptions:ConnectionString1"]
        ?? throw new Exception("WMS connection string is null in Configuration.");

    public static readonly string ActivityBoardConnectionString =
        Config["ActivityBoardOptions:ConnectionString"]
        ?? throw new Exception("Activity Board connection string is null in Configuration.");

    // SKU to watch for in database query
    public static readonly string[] SkuList =
        ProductAliasTable.GetKeys().ToArray();

    public static readonly string[] WarehouseList =
        Config["WarehouseList"]?.Split(',')
        ?? throw new Exception("List of warehouse codes is null in Configuration file.");

    // Constants
    public static readonly string? FromGlobalPartnerRoleClassificationCode =
        Config["Pip4C1:FromGlobalPartnerRoleClassificationCode"];

    public static readonly string? FromGlobalSupplyChainCode =
        Config["Pip4C1:FromGlobalSupplyChainCode"];

    public static readonly string? FromGlobalPartnerClassificationCode =
        Config["Pip4C1:FromGlobalPartnerClassificationCode"];

    public static readonly string? GlobalDocumentFunctionCode =
        Config["Pip4C1:GlobalDocumentFunctionCode"];

    public static readonly string? InventoryProprietaryDomainIdentifier1 =
        Config["Pip4C1:InventoryProprietaryDomainIdentifier1"];

    public static readonly string? InventoryProprietaryDomainIdentifier2 =
        Config["Pip4C1:InventoryProprietaryDomainIdentifier2"];

    public static readonly string? InventoryProprietaryIdentifierAuthority =
        Config["Pip4C1:InventoryProprietaryIdentifierAuthority"];

    public static readonly string? InventoryGlobalPartnerClassificationCode =
        Config["Pip4C1:InventoryGlobalPartnerClassificationCode"];

    public static readonly string? ToContactName =
        Config["Pip4C1:ToContactName"];

    public static readonly string? ToGlobalPartnerRoleClassificationCode =
        Config["Pip4C1:ToGlobalPartnerRoleClassificationCode"];

    public static readonly string? ToGlobalSupplyChainCode =
        Config["Pip4C1:ToGlobalSupplyChainCode"];

    public static readonly string? ToGlobalPartnerClassificationCode =
        Config["Pip4C1:ToGlobalPartnerClassificationCode"];

    public static readonly string? RinchemDuns = Config["Pip4C1:RinchemDuns"];
    public static readonly string? RinchemContactName = Config["Pip4C1:RinchemContactName"];
    public static readonly string? RinchemEmailAddress = Config["Pip4C1:RinchemEmailAddress"];
    public static readonly string? RinchemTelephoneNumber = Config["Pip4C1:RinchemTelephoneNumber"];
    public static readonly string? IntelDuns = Config["Pip4C1:IntelDuns"];
    public static readonly string? IntelEmailAddress = Config["Pip4C1:IntelEmailAddress"];
    public static readonly string? IntelTelephoneNumber = Config["Pip4C1:IntelTelephoneNumber"];
}