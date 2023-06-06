using Microsoft.Extensions.Configuration;

namespace IntelSap.AdvanceShipmentNotification.Tests;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();

    // public static readonly string? Environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");
    //
    // // Logging
    // public static readonly string LogsFilePath = Root["Configuration:LogsFilePath"];
    // public static readonly string DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];
    // Email Options
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");
    // // Intel Options
    // public static readonly string IntelApiConnection = Root["IntelConnection:ApiEndpoint"];
    // public static readonly string IntelCertificatePath = Root["IntelConnection:IntelCertificatePath"];
    // public static readonly string RinchemCertificatePath = Root["IntelConnection:RinchemCertificatePath"];
    // public static readonly string RinchemCertificateWithKey = Root["IntelConnection:RinchemCertificateWithKey"];
    // public static readonly string PrivateKeyPassword = Root["IntelConnection:PrivateKeyPassword"];
    // // WMS Connection
    // public static readonly string WmsConnection = Root["WmsServerOptions:ConnectionString"];
    // // Headers
    // public static readonly string StandardName = Root["Headers:Preamble:StandardName"];
    // public static readonly string StandardVersion = Root["Headers:Preamble:StandardVersion"];
    // public static readonly bool SecureTransportRequired = Convert.ToBoolean(Root["Headers:Delivery:SecureTransportRequired"]);
    // public static readonly string MessageReceiverId = Root["Headers:Delivery:MessageReceiverId"];
    // public static readonly string MessageSenderId = Root["Headers:Delivery:MessageSenderId"];
    // public static readonly string MessageTrackingId = Root["Headers:Delivery:MessageTrackingId"];
    // // SQLite
    // public static readonly string ActivityBoardConnection = Root["Sqlite:ActivityBoardConnectionString"];
    public static readonly bool IsFinal3B2 = Convert.ToBoolean(Root["3B2Info:IsFinal3B2"]);

    private static IConfigurationRoot Initialize()
    {
        if (Root != null) return Root;

        Root = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.xUnitTests.json", true, true)
            .AddEnvironmentVariables()
            .Build();

        return Root;
    }
}