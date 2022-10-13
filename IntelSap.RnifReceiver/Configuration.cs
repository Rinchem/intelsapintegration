namespace IntelSap.RnifReceiver;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();

    public static readonly string? Environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Logging.
    public static readonly string LogsFilePath = Root["Configuration:LogsFilePath"];
    public static readonly string DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];
    public static readonly bool SkipAckStep = Convert.ToBoolean(Root["Configuration:SkipAckStep"]);
    // Certificates.
    public static readonly string TradingPartnersSigningCert = Root["IntelConnection:TradingPartnersSigningCert"];
    // Email.
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");
    // Endpoints.
    public static readonly string EndpointTo3B12R = Root["PipEndpoints:3B12R"];
    public static readonly string EndpointTo3A13 = Root["PipEndpoints:3A13"];
    public static readonly string EndpointTo4C1 = Root["PipEndpoints:4C1"];
    // Intel Options
    public static readonly string CustomerEndpoint = Root["IntelConnection:CustomerEndpoint"];
    public static readonly string RinchemCertificateWithKey = Root["IntelConnection:RinchemCertificateWithKey"];
    public static readonly string PrivateKeyPassword = Root["IntelConnection:PrivateKeyPassword"];
    // Pip Options
    public static readonly bool SecureTransport = Convert.ToBoolean(Root["PipOptions:SecureTransport"]);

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