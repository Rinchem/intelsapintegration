using ChemStarCommon.Encryption;
using IntelSap.Common;
using IntelSap.PurchaseOrderInformation.Payload;

namespace IntelSap.PurchaseOrderInformation;

internal class Configuration
{
    public static IConfigurationRoot Config = Decryptor.DecryptSettingsAndLoad("IntelSap3A13AppSettings").Result;

    public static readonly string? Environment =
        System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Logging
    public static readonly string? LogsFilePath = Config["Configuration:LogsFilePath"];
    public static readonly string? DebugLogsFilePath = Config["Configuration:DebugLogsFilePath"];

    // Email
    public static readonly IConfigurationSection EmailOptions = Config.GetSection("EmailOptions");

    public static readonly string EasyLinkPayloadDirectory =
        Config["FileServer:GeneratedPayloadsDirectory"]
        ?? throw new Exception("Directory for generated payloads is null in Configuration.");

    public static readonly string ActivityBoardConnectionString =
        Config["ActivityBoardOptions:ConnectionString"]
        ?? throw new Exception("Activity Board connection string is null in Configuration.");

    public static readonly string PurchaseOrderDatabaseConnectionString =
        Config["Configuration:PurchaseOrderConnectionString"] ??
        throw new Exception("Purchase Order Connection String is null in Configuration.");

    public static readonly string ReferenceIdPrefix =
        Config["Pip3A13:ReferenceIdPrefix"] ??
        throw new Exception("Purchase Order Connection String is null in Configuration.");

    public static AliasTable WarehouseAliasTable =
        new(Config.GetSection("Pip3A13:WarehouseAliases") ??
            throw new Exception("SupplierAliases is null in Configuration."));

    public static readonly AliasObjectTable<ProductMappingOptions> ProductAliasTable =
        new(Config.GetSection("Pip3A13:ProductAliases"), section => new ProductMappingOptions
        {
            RinchemSupplierCode = section["RinchemSupplierCode"] ??
                                  throw new Exception("RinchemSupplierCode is null in Configuration."),
            RinchemUom = section["RinchemUom"] ?? throw new Exception("RinchemUom is null in Configuration."),
            RinchemUomConversionFactor = int.Parse(section["RinchemUomConversionFactor"] ??
                                                   throw new Exception("RinchemUom is null in Configuration."))
        });

    public static readonly IConfigurationSection EasyLinkCredentials =
        Config.GetSection("EasyLinkApiOptions");
}