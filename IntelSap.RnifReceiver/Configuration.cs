using ChemStarCommon.Encryption;

namespace IntelSap.RnifReceiver;

internal class Configuration
{
    public static IConfigurationRoot Config = Decryptor.DecryptSettingsAndLoad("IntelSapReceiverAppSettings").Result;

    public static readonly string? Environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // Logging.
    public static readonly string LogsFilePath = Config["Configuration:LogsFilePath"];
    public static readonly string DebugLogsFilePath = Config["Configuration:DebugLogsFilePath"];
    public static readonly bool SkipAckStep = Convert.ToBoolean(Config["Configuration:SkipAckStep"]);
    // Certificates.
    public static readonly string TradingPartnersSigningCert = Config["IntelConnection:TradingPartnersSigningCert"];
    // Email.
    public static readonly IConfigurationSection EmailOptions = Config.GetSection("EmailOptions");
    // Endpoints.
    public static readonly string EndpointTo3B12R = Config["PipEndpoints:3B12R"];
    public static readonly string EndpointTo3A13 = Config["PipEndpoints:3A13"];
    public static readonly string EndpointTo4C1 = Config["PipEndpoints:4C1"];
    // Intel Options
    public static readonly string CustomerEndpoint = Config["IntelConnection:CustomerEndpoint"];
    public static readonly string RinchemCertificateWithKey = Config["IntelConnection:RinchemCertificateWithKey"];
    public static readonly string PrivateKeyPassword = Config["IntelConnection:PrivateKeyPassword"];
    // Pip Options
    public static readonly bool SecureTransport = Convert.ToBoolean(Config["PipOptions:SecureTransport"]);
}