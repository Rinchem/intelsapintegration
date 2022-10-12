namespace IntelSap.WasteUpdate;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();

    public static readonly string? Environment =
        System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Logging
    public static readonly string? LogsFilePath = Root["Configuration:LogsFilePath"];
    public static readonly string? DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];

    // Email
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");

    public static readonly string WmsConnectionString =
        Root["WmsServerOptions:ConnectionString"]
        ?? throw new Exception("WMS connection string is null in Configuration.");

    public static readonly string ActivityBoardConnectionString =
        Root["ActivityBoardOptions:ConnectionString"]
        ?? throw new Exception("Activity Board connection string is null in Configuration.");

    // Api
    public static readonly string? RnifEndpoint = Root["Api:RnifEndpoint"];

    // Cert handling
    public static readonly string? SigningCertificate = Root["Certificates:SigningCertificate"];
    public static readonly string? PrivateKeyPassword = Root["Certificates:PrivateKeyPassword"];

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