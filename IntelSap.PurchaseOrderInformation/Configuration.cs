using IntelSap.Common;
using IntelSap.PurchaseOrderInformation.Payload;

namespace IntelSap.PurchaseOrderInformation;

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

    // FileServer
    public static readonly string ServerHost =
        Root["FileServer:Host"]
        ?? throw new Exception("File server host is null in Configuration.");

    public static readonly int ServerPort = Convert.ToInt32(Root["FileServer:Port"]);

    public static readonly string ServerUsername =
        Root["FileServer:Username"]
        ?? throw new Exception("File server username is null in Configuration.");

    public static readonly string ServerPassword =
        Root["FileServer:Password"]
        ?? throw new Exception("File server password is null in Configuration.");

    public static readonly string EasyLinkPayloadDirectory =
        Root["FileServer:GeneratedPayloadsDirectory"]
        ?? throw new Exception("Directory for generated payloads is null in Configuration.");

    public static readonly string ActivityBoardConnectionString =
        Root["ActivityBoardOptions:ConnectionString"]
        ?? throw new Exception("Activity Board connection string is null in Configuration.");

    public static readonly string PurchaseOrderDatabaseConnectionString =
        Root["Configuration:PurchaseOrderConnectionString"] ??
        throw new Exception("Purchase Order Connection String is null in Configuration.");


    public static readonly string ReferenceIdPrefix =
        Root["Pip3A13:ReferenceIdPrefix"] ??
        throw new Exception("Purchase Order Connection String is null in Configuration.");

    public static AliasTable WarehouseAliasTable =
        new(Root.GetSection("Pip3A13:WarehouseAliases") ??
            throw new Exception("SupplierAliases is null in Configuration."));

    public static readonly AliasObjectTable<ProductMappingOptions> ProductAliasTable =
        new(Root.GetSection("Pip3A13:ProductAliases"), section => new ProductMappingOptions
        {
            RinchemSupplierCode = section["RinchemSupplierCode"] ??
                                  throw new Exception("RinchemSupplierCode is null in Configuration."),
            RinchemUom = section["RinchemUom"] ?? throw new Exception("RinchemUom is null in Configuration."),
            RinchemUomConversionFactor = int.Parse(section["RinchemUomConversionFactor"] ??
                                                   throw new Exception("RinchemUom is null in Configuration."))
        });


    // Api
    public static readonly string? RnifEndpoint = Root["Api:RnifEndpoint"];

    public static readonly IConfigurationSection EasyLinkCredentials =
        Root.GetSection("Api:EasyLinkCredentials");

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