using ChemStarCommon.Encryption;
using IntelSap.Common;
using IntelSap.PurchaseOrderConfirmation.Simple4B2Payload;
using Microsoft.Extensions.Configuration;

namespace IntelSap.PurchaseOrderConfirmation;

internal class Configuration
{
    public static IConfigurationRoot Config = Decryptor.DecryptSettingsAndLoad("IntelSap4B2AppSettings").Result;

    public static readonly string? Environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // General Configuration
    public static readonly string LogsFilePath = Config["Configuration:LogsFilePath"];
    public static readonly string DebugLogsFilePath = Config["Configuration:DebugLogsFilePath"];
    public static readonly int TimerInterval = Convert.ToInt32(Config["Configuration:TimerInterval"]);

    public static string PurchaseOrderDatabaseConnectionString =
        Config["Configuration:PurchaseOrderConnectionString"];

    // Email Options
    public static readonly IConfigurationSection EmailOptions = Config.GetSection("EmailOptions");

    // Intel Options
    public static readonly IConfigurationSection PipOptions = Config.GetSection("RosettaNetOptions");

    // WMS Options
    public static readonly string WmsConnection = Config["WmsServerOptions:ConnectionString1"];
    public static readonly int OrderLimit = Convert.ToInt32(Config["WmsServerOptions:OrderLimit"]);
    public static int HoursToLookBack = Convert.ToInt32(Config["WmsServerOptions:HowManyHoursToLookBack"]);


    // SQLite
    public static readonly string ActivityBoardConnection = Config["Sqlite:ActivityBoardConnectionString"];

    // Mapping
    public static readonly string IntelDuns = Config["Pip4B2:IntelDuns"];
    public static readonly string RinchemDuns = Config["Pip4B2:RinchemDuns"];

    // Alias tables
    public static readonly AliasTable WarehouseAliasTable =
        new(Config.GetSection("Pip4b2").GetSection("WarehouseAliases"));

    public static readonly AliasTable SupplierAliasTable =
        new(Config.GetSection("Pip4b2").GetSection("SupplierAliases"));

    public static readonly AliasTable CarrierAliasTable =
        new(Config.GetSection("Pip4b2").GetSection("CarrierAliases"));

    public static readonly AliasObjectTable<ProductMappingOptions> ProductAliasTable =
        new(Config.GetSection("Pip4b2").GetSection("ProductAliases"), section => new ProductMappingOptions
        {
            StorageLocation = section["StorageLocation"],
            IntelUom = section["IntelUom"],
            IntelUomConversionFactor = int.Parse(section["IntelUomConversionFactor"])
        });

    public static readonly HashSet<string> InScopePartNumbers = ProductAliasTable.GetKeys().ToHashSet();

    // Constants
    public static readonly string DateTimeStringFormat = "yyyyMMddThhmmss.fffZ";
}