using Microsoft.Extensions.Configuration;

namespace IntelSap.PurchaseOrderConfirmation;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();

    public static readonly string? Environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Logging.
    public static readonly string LogsFilePath = Root["Configuration:LogsFilePath"];
    public static readonly string DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];
    // Email Options
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");

    // Intel Options
    public static readonly IConfigurationSection PipOptions = Root.GetSection("RosettaNetOptions");

    // WMS Options
    public static readonly string WmsConnection = Root["WmsServerOptions:ConnectionString"];
    public static readonly int OrderLimit = Convert.ToInt32(Root["WmsServerOptions:OrderLimit"]);

    // SQLite
    public static readonly string ActivityBoardConnection = Root["Sqlite:ActivityBoardConnectionString"];

    // Mapping
    public static readonly string IntelDuns = Root["Pip4B2:RinchemDuns"];
    public static readonly string RinchemDuns = Root["Pip4B2:RinchemDuns"];

    public static readonly string DateTimeStringFormat = "yyyyMMddThhmmss.fffZ";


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