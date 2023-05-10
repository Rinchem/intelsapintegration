using ChemStarCommon.Encryption;
using IntelSap.AdvanceShipmentNotification.Simple3B2Payload;
using IntelSap.Common;
using Microsoft.Extensions.Configuration;

namespace IntelSap.AdvanceShipmentNotification;

public class Configuration
{
    private static IConfigurationRoot Config = Decryptor.DecryptSettingsAndLoad("IntelSap3B2AppSettings").Result;

    public string? Environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Config
    public readonly string LogsFilePath = Config["Configuration:LogsFilePath"];
    public readonly string DebugLogsFilePath = Config["Configuration:DebugLogsFilePath"];
    public readonly int TimerInterval = Convert.ToInt32(Config["Configuration:TimerInterval"]);

    // Email Options
    public readonly IConfigurationSection EmailOptions = Config.GetSection("EmailOptions");

    // Intel Options
    public readonly IConfigurationSection PipOptions = Config.GetSection("RosettaNetOptions");

    // WMS
    public readonly string WmsDbConnection = Config["WmsServerOptions:ConnectionString1"];
    public readonly int WmsOrderLimit = Convert.ToInt32(Config["WmsServerOptions:WmsOrderLimit"]);
    public readonly int WmsLookBackInHours = Convert.ToInt32(Config["WmsServerOptions:HowManyHoursToLookBack"]);

    // SQLite
    public readonly string ActivityBoardDbConnection = Config["Sqlite:ActivityBoardConnectionString"];
    public readonly string ReservationIdDbConnection = Config["Sqlite:ReservationIdConnectionString"];
    public readonly string PurchaseOrderDbConnection = Config["Sqlite:PurchaseOrderDbConnection"];

    // Pip Info
    public readonly bool IsFinal3B2 = Convert.ToBoolean(Config["3B2Info:IsFinal3B2"]);
    public static readonly string RinchemDunsNumber = Config["3B2Info:RinchemDunsNumber"];
    public static readonly string IntelDunsNumber = Config["3B2Info:IntelDunsNumber"];
    public static readonly string RinchemEmail = Config["3B2Info:RinchemEmail"];
    public static readonly AliasTable IntelPlantCodeTable = new(Config.GetSection("IntelPlantCodeTable"));
    public static readonly AliasTable CarrierServiceTable = new(Config.GetSection("CarrierServicesTable"));

    public static readonly AliasObjectTable<ProductMappingOptions> ProductAliasTable =
        new(Config.GetSection("ProductAliasesTable"), section => new ProductMappingOptions
        {
            StorageLocation = section["StorageLocation"],
            IntelUom = section["IntelUom"],
            IntelUomConversionFactor = int.Parse(section["IntelUomConversionFactor"])
        });

    public static readonly HashSet<string> InScopePartNumbers = ProductAliasTable.GetKeys().ToHashSet();
}