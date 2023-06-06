using ChemStarCommon.Encryption;

namespace IntelSap.WasteUpdate;

internal class Configuration
{
    public static IConfigurationRoot Config = Decryptor.DecryptSettingsAndLoad("IntelSap4C1WasteAppSettings").Result;

    public static readonly string? Environment =
        System.Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

    // Logging
    public static readonly string? LogsFilePath = Config["Configuration:LogsFilePath"];
    public static readonly string? DebugLogsFilePath = Config["Configuration:DebugLogsFilePath"];

    // Aliases
    public static readonly IConfigurationSection WarehouseAliases =
        Config.GetSection("Aliases:Warehouse");

    // Email
    public static readonly IConfigurationSection EmailOptions = Config.GetSection("EmailOptions");

    public static readonly List<string> WarehouseEmailAddresses =
        Config["WarehouseEmailAddresses"]?.Split(',').ToList()
        ?? throw new Exception("List of warehouse codes is null in Configuration file.");

    // Database
    public static readonly string WmsConnectionString =
        Config["WmsServerOptions:ConnectionString1"]
        ?? throw new Exception("WMS connection string is null in Configuration.");

    public static readonly string ActivityBoardConnectionString =
        Config["ActivityBoardOptions:ConnectionString"]
        ?? throw new Exception("Activity Board connection string is null in Configuration.");

    // Disposition
    public static readonly string TecSysEndpoint =
        Config["TecSys:Endpoint"]
        ?? throw new Exception("TecSys Endpoint is null in Configuration.");

    public static readonly string TecSysUsername =
        Config["TecSys:Username"]
        ?? throw new Exception("TecSys Username is null in Configuration.");

    public static readonly string TecSysPassword =
        Config["TecSys:Password"]
        ?? throw new Exception("TecSys Password is null in Configuration.");
}