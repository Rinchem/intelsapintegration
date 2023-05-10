using ChemStarCommon.Encryption;

namespace IntelSap.ShippingOrderRequest;

internal class Configuration
{
    public static IConfigurationRoot Config = Decryptor.DecryptSettingsAndLoad("IntelSap3B12RAppSettings").Result;
    // Logging.
    public static readonly string LogsFilePath = Config["Configuration:LogsFilePath"];
    public static readonly string DebugLogsFilePath = Config["Configuration:DebugLogsFilePath"];
    // Email Options
    public static readonly IConfigurationSection EmailOptions = Config.GetSection("EmailOptions");
    // SQLite
    public static readonly string ActivityBoardDbConnection = Config["Sqlite:ActivityBoardDbConnectionString"];
    public static readonly string ReservationIdDbConnection = Config["Sqlite:ReservationIdDbConnectionString"];
}