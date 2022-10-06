namespace IntelSapIntegration.ShippingOrderRequest;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();

    public static readonly string? Environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Logging.
    public static readonly string LogsFilePath = Root["Configuration:LogsFilePath"];
    public static readonly string DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];
    // Email Options
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");
    // SQLite
    public static readonly string ActivityBoardConnection = Root["Sqlite:ActivityBoardConnectionString"];
    public static readonly string ReservationIdStorageConnection = Root["Sqlite:ReservationIdStorageConnectionString"];
    // Intel Options
    public static readonly string CustomerEndpoint = Root["Configuration:CustomerEndpoint"];
    public static readonly string RinchemCertificateWithKey = Root["IntelConnection:RinchemCertificateWithKey"];
    public static readonly string PrivateKeyPassword = Root["IntelConnection:PrivateKeyPassword"];

    private static IConfigurationRoot Initialize()
    {
        if (Root != null) return Root;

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