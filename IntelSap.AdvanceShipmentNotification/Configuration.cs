using Microsoft.Extensions.Configuration;

namespace IntelSap.AdvanceShipmentNotification;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();

    public static readonly string? Environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Config
    public static readonly string LogsFilePath = Root["Configuration:LogsFilePath"];
    public static readonly string DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];
    public static readonly int OrderLimit = Convert.ToInt32(Root["Configuration:OrderLimit"]);
    // Email Options
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");
    // Intel Options
    public static readonly IConfigurationSection PipOptions = Root.GetSection("RosettaNetOptions");
    // WMS
    public static readonly string WmsConnection = Root["WmsServerOptions:ConnectionString"];
    // SQLite
    public static readonly string ActivityBoardConnection = Root["Sqlite:ActivityBoardConnectionString"];
    public static readonly string ReservationIdStorageConnection = Root["Sqlite:ReservationIdStorageConnectionString"];
    // Pip Info
    public static readonly string RinchemDunsNumber = Root["3B2Info:RinchemDunsNumber"];
    public static readonly string IntelDunsNumber = Root["3B2Info:IntelDunsNumber"];
    public static readonly IConfigurationSection IntelPlantCodeTable = Root.GetSection("IntelPlantCodeTable");
    public static readonly IConfigurationSection ProprietaryLocationIdTable = Root.GetSection("ProprietaryLocationIdTable");
    public static readonly bool IsFinal3B2 = Convert.ToBoolean(Root["3B2Info:IsFinal3B2"]);
    // Test Env
    public static readonly bool TestEnvironmentOverride = Convert.ToBoolean(Root["TestEnvSettings:TestEnvOverrideFlag"]);
    public static readonly string TestOrderNumber = Root["TestEnvSettings:OrderNumber"];
    public static readonly string PathToOverrideFile = Root["TestEnvSettings:PathToOverrideFile"];
    public static readonly bool ServiceContentOverride = Convert.ToBoolean(Root["TestEnvSettings:ServiceContentOverride"]);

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