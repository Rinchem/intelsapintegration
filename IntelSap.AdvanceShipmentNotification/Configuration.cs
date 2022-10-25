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

    public static readonly HashSet<string> InScopePartNumbers = Root["WmsServerOptions:InScopePartNumbers"]
        .Split(";")
        .ToHashSet();

    // SQLite
    public readonly string ActivityBoardDbConnection = Root["Sqlite:ActivityBoardConnectionString"];
    public readonly string ReservationIdDbConnection = Root["Sqlite:ReservationIdConnectionString"];
    public readonly string PurchaseOrderDbConnection = Root["Sqlite:PurchaseOrderDbConnection"];

    // Pip Info
    public readonly bool IsFinal3B2 = Convert.ToBoolean(Root["3B2Info:IsFinal3B2"]);
    public static readonly string RinchemDunsNumber = Root["3B2Info:RinchemDunsNumber"];
    public static readonly string IntelDunsNumber = Root["3B2Info:IntelDunsNumber"];
    public static readonly IConfigurationSection IntelPlantCodeTable = Root.GetSection("IntelPlantCodeTable");

    public static readonly IConfigurationSection ProprietaryLocationIdTable =
        Root.GetSection("ProprietaryLocationIdTable");

    public static readonly AliasTable CarrierServiceTable = new(Root.GetSection("CarrierServicesTable"));

    // Test Env
    public readonly bool TestEnvironmentOverride =
        Convert.ToBoolean(Root["TestEnvSettings:TestEnvOverrideFlag"]);

    public readonly string TestOrderNumber = Root["TestEnvSettings:OrderNumber"];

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