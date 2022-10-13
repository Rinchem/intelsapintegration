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
    public static readonly string IntelApiConnection = Root["IntelConnection:ApiEndpoint"];
    public static readonly string IntelCertificatePath = Root["IntelConnection:IntelCertificatePath"];
    public static readonly string RinchemCertificatePath = Root["IntelConnection:RinchemCertificatePath"];
    public static readonly string RinchemCertificateWithKey = Root["IntelConnection:RinchemCertificateWithKey"];
    public static readonly string PrivateKeyPassword = Root["IntelConnection:PrivateKeyPassword"];
    // WMS Options
    public static readonly string WmsConnection = Root["WmsServerOptions:ConnectionString"];
    public static readonly int OrderLimit = Convert.ToInt32(Root["WmsServerOptions:OrderLimit"]);
    // Headers
    public static readonly string StandardName = Root["Headers:Preamble:StandardName"];
    public static readonly string StandardVersion = Root["Headers:Preamble:StandardVersion"];
    public static readonly bool SecureTransportRequired = Convert.ToBoolean(Root["Headers:Delivery:SecureTransportRequired"]);
    public static readonly string MessageReceiverId = Root["Headers:Delivery:MessageReceiverId"];
    public static readonly string MessageSenderId = Root["Headers:Delivery:MessageSenderId"];
    public static readonly string MessageTrackingId = Root["Headers:Delivery:MessageTrackingId"];
    public static readonly string BusinessActivity = Root["Headers:Additional:BusinessActivity"];

    // SQLite
    public static readonly string ActivityBoardConnection = Root["Sqlite:ActivityBoardConnectionString"];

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