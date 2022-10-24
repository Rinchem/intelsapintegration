using IntelSap.Common;
using Microsoft.Extensions.Configuration;

namespace IntelSap.AdvanceShipmentNotification;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();

    public static readonly string? Environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Config
    public static readonly string LogsFilePath = Root["Configuration:LogsFilePath"];
    public static readonly string DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];
    // Email Options
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");
    // Intel Options
    public static readonly IConfigurationSection PipOptions = Root.GetSection("RosettaNetOptions");
    // WMS
    public static readonly string WmsDbConnection = Root["WmsServerOptions:ConnectionString"];
    public static readonly int WmsOrderLimit = Convert.ToInt32(Root["WmsServerOptions:WmsOrderLimit"]);
    public static readonly int WmsLookBackInHours = Convert.ToInt32(Root["WmsServerOptions:HowManyHoursToLookBack"]);

    public static readonly HashSet<string> InScopePartNumbers = Root["WmsServerOptions:InScopePartNumbers"]
        .Split(";")
        .ToHashSet();

    // SQLite
    public static readonly string ActivityBoardDbConnection = Root["Sqlite:ActivityBoardConnectionString"];
    public static readonly string ReservationIdDbConnection = Root["Sqlite:ReservationIdConnectionString"];
    // Pip Info
    public static readonly bool IsFinal3B2 = Convert.ToBoolean(Root["3B2Info:IsFinal3B2"]);
    public static readonly string RinchemDunsNumber = Root["3B2Info:RinchemDunsNumber"];
    public static readonly string IntelDunsNumber = Root["3B2Info:IntelDunsNumber"];
    public static readonly IConfigurationSection IntelPlantCodeTable = Root.GetSection("IntelPlantCodeTable");
    public static readonly IConfigurationSection ProprietaryLocationIdTable = Root.GetSection("ProprietaryLocationIdTable");

    public static readonly AliasTable CarrierServiceTable = new(Root.GetSection("CarrierServicesTable"));

    // Test Env
    public static readonly bool TestEnvironmentOverride = Convert.ToBoolean(Root["TestEnvSettings:TestEnvOverrideFlag"]);
    public static readonly string TestOrderNumber = Root["TestEnvSettings:OrderNumber"];
    public static readonly bool ServiceContentOverride = Convert.ToBoolean(Root["TestEnvSettings:ServiceContentOverride"]);
    public static readonly string PathToOverrideFile = Root["TestEnvSettings:PathToOverrideFile"];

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