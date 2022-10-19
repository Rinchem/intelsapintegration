namespace IntelSap.ShippingOrderRequest;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();
    // Logging.
    public static readonly string LogsFilePath = Root["Configuration:LogsFilePath"];
    public static readonly string DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];
    // Email Options
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");
    // SQLite
    public static readonly string ActivityBoardDbConnection = Root["Sqlite:ActivityBoardDbConnectionString"];
    public static readonly string ReservationIdDbConnection = Root["Sqlite:ReservationIdDbConnectionString"];

    private static IConfigurationRoot Initialize()
    {
        var devEnvironment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

        Root = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddJsonFile($"appsettings.{devEnvironment}.json", true, true)
            .AddEnvironmentVariables()
            .Build();

        return Root;
    }
}