namespace IntelSapIntegration.RnifReceiver;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();

    public static readonly string? Environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Logging.
    public static readonly string LogsFilePath = Root["Configuration:LogsFilePath"];
    public static readonly string DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];
    // Certificates.
    public static readonly string TradingPartnersSigningCert = Root["IntelConnection:TradingPartnersSigningCert"];
    // public static readonly string IntelApiConnection = Root["IntelConnection:ApiEndpoint"];
    // public static readonly string IntelCertificatePath = Root["IntelConnection:IntelCertificatePath"];
    // Email.
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");
    // Endpoints.
    public static readonly string EndpointTo3B12R = Root["PipEndpoints:3B12R"];
    public static readonly string EndpointTo3A13 = Root["PipEndpoints:3A13"];
    public static readonly string EndpointTo4C1 = Root["PipEndpoints:4C1"];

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