using Microsoft.Extensions.Configuration;

namespace _3B12R.TestSender;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();

    public static readonly string? Environment =
        System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Logging.
    public static readonly string LogsFilePath = Root["Configuration:LogsFilePath"];

    public static readonly string DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];

    // Email.
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");

    // Endpoints.
    public static readonly string ReceivingPipEndpoint = Root["PipEndpoints:ReceivingPipEndpoint"];

    // Certificates
    public static readonly string SigningCertificate =
        Root["IntelConnection:RinchemCertificatePath"];

    public static readonly string PrivateKeyPassword = Root["IntelConnection:PrivateKeyPassword"];

    // 3B12R Test data.
    public static readonly string OrderNumber = Root["TestValues:OrderNumber"];
    public static readonly string ReservationNumber = Root["TestValues:ReservationNumber"];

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