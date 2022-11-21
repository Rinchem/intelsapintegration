namespace IntelSap.WasteUpdate;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();

    public static readonly string? Environment =
        System.Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

    // Logging
    public static readonly string? LogsFilePath = Root["Configuration:LogsFilePath"];
    public static readonly string? DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];

    // Aliases
    public static readonly IConfigurationSection WarehouseAliases =
        Root.GetSection("Aliases:Warehouse");

    // Email
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");

    public static readonly List<string> WarehouseEmailAddresses =
        Root["WarehouseEmailAddresses"]?.Split(',').ToList()
        ?? throw new Exception("List of warehouse codes is null in Configuration file.");

    // Database
    public static readonly string WmsConnectionString =
        Root["WmsServerOptions:ConnectionString"]
        ?? throw new Exception("WMS connection string is null in Configuration.");

    public static readonly string ActivityBoardConnectionString =
        Root["ActivityBoardOptions:ConnectionString"]
        ?? throw new Exception("Activity Board connection string is null in Configuration.");

    // Disposition
    public static readonly string TecSysEndpoint =
        Root["TecSys:TecSysEndpoint"]
        ?? throw new Exception("TecSys Endpoint is null in Configuration.");

    public static readonly string TecSysUsername =
        Root["TecSys:TecSysUsername"]
        ?? throw new Exception("TecSys Username is null in Configuration.");

    public static readonly string TecSysPassword =
        Root["TecSys:TecSysPassword"]
        ?? throw new Exception("TecSys Password is null in Configuration.");

    private static IConfigurationRoot Initialize()
    {
        var devEnvironment = System.Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

        Root = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddJsonFile($"appsettings.{devEnvironment}.json", true, true)
            .AddEnvironmentVariables()
            .Build();

        return Root;
    }
}