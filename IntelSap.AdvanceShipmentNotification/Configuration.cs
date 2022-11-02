using IntelSap.AdvanceShipmentNotification.Simple3B2Payload;
using IntelSap.Common;
using Microsoft.Extensions.Configuration;

namespace IntelSap.AdvanceShipmentNotification;

public class Configuration
{
    private static IConfigurationRoot Root = Initialize();

    public string? Environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Config
    public readonly string LogsFilePath = Root["Configuration:LogsFilePath"];

    public readonly string DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];

    // Email Options
    public readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");

    // Intel Options
    public readonly IConfigurationSection PipOptions = Root.GetSection("RosettaNetOptions");

    // WMS
    public readonly string WmsDbConnection = Root["WmsServerOptions:ConnectionString"];
    public readonly int WmsOrderLimit = Convert.ToInt32(Root["WmsServerOptions:WmsOrderLimit"]);
    public readonly int WmsLookBackInHours = Convert.ToInt32(Root["WmsServerOptions:HowManyHoursToLookBack"]);

    // SQLite
    public readonly string ActivityBoardDbConnection = Root["Sqlite:ActivityBoardConnectionString"];
    public readonly string ReservationIdDbConnection = Root["Sqlite:ReservationIdConnectionString"];
    public readonly string PurchaseOrderDbConnection = Root["Sqlite:PurchaseOrderDbConnection"];

    // Pip Info
    public readonly bool IsFinal3B2 = Convert.ToBoolean(Root["3B2Info:IsFinal3B2"]);
    public static readonly string RinchemDunsNumber = Root["3B2Info:RinchemDunsNumber"];
    public static readonly string IntelDunsNumber = Root["3B2Info:IntelDunsNumber"];
    public static readonly string RinchemEmail = Root["3B2Info:RinchemEmail"];
    public static readonly AliasTable IntelPlantCodeTable = new(Root.GetSection("IntelPlantCodeTable"));
    public static readonly AliasTable CarrierServiceTable = new(Root.GetSection("CarrierServicesTable"));

    public static readonly AliasObjectTable<ProductMappingOptions> ProductAliasTable =
        new(Root.GetSection("ProductAliasesTable"), section => new ProductMappingOptions
        {
            StorageLocation = section["StorageLocation"],
            IntelUom = section["IntelUom"],
            IntelUomConversionFactor = int.Parse(section["IntelUomConversionFactor"])
        });

    public static readonly HashSet<string> InScopePartNumbers = ProductAliasTable.GetKeys().ToHashSet();

    // Test Env
    public readonly bool ServiceContentOverride =
        Convert.ToBoolean(Root["TestEnvSettings:ServiceContentOverride"]);

    public readonly string PathToOverrideFile = Root["TestEnvSettings:PathToOverrideFile"];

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