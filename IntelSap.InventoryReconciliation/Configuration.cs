using ChemStarCommon.Exceptions;
using IntelSap.Common;
using IntelSap.InventoryReconciliation.Domain;
using Microsoft.Extensions.Configuration;

namespace IntelSap.InventoryReconciliation;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();

    public static readonly string? Environment =
        System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Logging
    public static readonly string? LogsFilePath = Root["Configuration:LogsFilePath"];
    public static readonly string? DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];

    // Email
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");

    // RosettaNet
    public static readonly IConfigurationSection RosettaNetOptions =
        Root.GetSection("RosettaNetOptions");

    // Alias Tables
    public static readonly IConfigurationSection WarehouseAliases =
        Root.GetSection("Aliases:Warehouse");

    public static readonly IConfigurationSection HoldCodeAliases =
        Root.GetSection("Aliases:HoldCode");

    public static readonly AliasObjectTable<ProductAliasOptions> ProductAliasTable =
        new(Root.GetSection("Aliases:ProductAliases"), section => new ProductAliasOptions
        {
            StorageLocation = section["StorageLocation"]
                              ?? throw new ChemStarTechnicalException("StorageLocation is null in configuration."),
            IntelUom = section["IntelUom"]
                       ?? throw new ChemStarTechnicalException("IntelUom is null in configuration."),
            IntelUomConversionFactor = int.Parse(
                section["IntelUomConversionFactor"]
                ?? throw new ChemStarTechnicalException("IntelUomConversionFactor is null in configuration.")
            )
        });

    // Database
    public static readonly string WmsConnectionString =
        Root["WmsServerOptions:ConnectionString"]
        ?? throw new Exception("WMS connection string is null in Configuration.");

    public static readonly string ActivityBoardConnectionString =
        Root["ActivityBoardOptions:ConnectionString"]
        ?? throw new Exception("Activity Board connection string is null in Configuration.");

    // SKU to watch for in database query
    public static readonly string[] SkuList =
        ProductAliasTable.GetKeys().ToArray();

    public static readonly string[] WarehouseList =
        Root["WarehouseList"]?.Split(',')
        ?? throw new Exception("List of warehouse codes is null in Configuration file.");

    // Constants
    public static readonly string? FromGlobalPartnerRoleClassificationCode =
        Root["Pip4C1:FromGlobalPartnerRoleClassificationCode"];

    public static readonly string? FromGlobalSupplyChainCode =
        Root["Pip4C1:FromGlobalSupplyChainCode"];

    public static readonly string? FromGlobalPartnerClassificationCode =
        Root["Pip4C1:FromGlobalPartnerClassificationCode"];

    public static readonly string? GlobalDocumentFunctionCode =
        Root["Pip4C1:GlobalDocumentFunctionCode"];

    public static readonly string? InventoryProprietaryDomainIdentifier1 =
        Root["Pip4C1:InventoryProprietaryDomainIdentifier1"];

    public static readonly string? InventoryProprietaryDomainIdentifier2 =
        Root["Pip4C1:InventoryProprietaryDomainIdentifier2"];

    public static readonly string? InventoryProprietaryIdentifierAuthority =
        Root["Pip4C1:InventoryProprietaryIdentifierAuthority"];

    public static readonly string? InventoryGlobalPartnerClassificationCode =
        Root["Pip4C1:InventoryGlobalPartnerClassificationCode"];

    public static readonly string? ToContactName =
        Root["Pip4C1:ToContactName"];

    public static readonly string? ToGlobalPartnerRoleClassificationCode =
        Root["Pip4C1:ToGlobalPartnerRoleClassificationCode"];

    public static readonly string? ToGlobalSupplyChainCode =
        Root["Pip4C1:ToGlobalSupplyChainCode"];

    public static readonly string? ToGlobalPartnerClassificationCode =
        Root["Pip4C1:ToGlobalPartnerClassificationCode"];

    public static readonly string? RinchemDuns = Root["Pip4C1:RinchemDuns"];
    public static readonly string? RinchemContactName = Root["Pip4C1:RinchemContactName"];
    public static readonly string? RinchemEmailAddress = Root["Pip4C1:RinchemEmailAddress"];
    public static readonly string? RinchemTelephoneNumber = Root["Pip4C1:RinchemTelephoneNumber"];
    public static readonly string? IntelDuns = Root["Pip4C1:IntelDuns"];
    public static readonly string? IntelEmailAddress = Root["Pip4C1:IntelEmailAddress"];
    public static readonly string? IntelTelephoneNumber = Root["Pip4C1:IntelTelephoneNumber"];

    // Test Env
    public static readonly bool ServiceContentOverride =
        Convert.ToBoolean(Root["TestEnvSettings:ServiceContentOverride"]);

    public static readonly string PathToOverrideFile =
        Root["TestEnvSettings:PathToOverrideFile"]
        ?? throw new Exception("PathToOverrideFile is null in Configuration.");

    private static IConfigurationRoot Initialize()
    {
        var devEnvironment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

        Root = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddJsonFile($"appsettings.{devEnvironment}.json", true, true)
            .AddEnvironmentVariables()
            .Build();

        return Root;
    }
}