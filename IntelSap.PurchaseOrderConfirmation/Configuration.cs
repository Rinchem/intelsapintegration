using IntelSap.Common;
using IntelSap.PurchaseOrderConfirmation.Simple4B2Payload;
using Microsoft.Extensions.Configuration;

namespace IntelSap.PurchaseOrderConfirmation;

internal class Configuration
{
    public static IConfigurationRoot Root = Initialize();

    public static readonly string? Environment = System.Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    // General Configuration
    public static readonly string LogsFilePath = Root["Configuration:LogsFilePath"];
    public static readonly string DebugLogsFilePath = Root["Configuration:DebugLogsFilePath"];

    public static string PurchaseOrderDatabaseConnectionString =
        Root["Configuration:PurchaseOrderConnectionString"];

    // Email Options
    public static readonly IConfigurationSection EmailOptions = Root.GetSection("EmailOptions");

    // Intel Options
    public static readonly IConfigurationSection PipOptions = Root.GetSection("RosettaNetOptions");

    // WMS Options
    public static readonly string WmsConnection = Root["WmsServerOptions:ConnectionString"];
    public static readonly int OrderLimit = Convert.ToInt32(Root["WmsServerOptions:OrderLimit"]);
    public static int HoursToLookBack = Convert.ToInt32(Root["WmsServerOptions:HowManyHoursToLookBack"]);


    // SQLite
    public static readonly string ActivityBoardConnection = Root["Sqlite:ActivityBoardConnectionString"];

    // Mapping
    public static readonly string IntelDuns = Root["Pip4B2:IntelDuns"];
    public static readonly string RinchemDuns = Root["Pip4B2:RinchemDuns"];

    // Alias tables
    public static readonly AliasTable WarehouseAliasTable =
        new(Root.GetSection("Pip4b2").GetSection("WarehouseAliases"));

    public static readonly AliasTable SupplierAliasTable =
        new(Root.GetSection("Pip4b2").GetSection("SupplierAliases"));

    public static readonly AliasTable CarrierAliasTable =
        new(Root.GetSection("Pip4b2").GetSection("CarrierAliases"));

    public static readonly AliasObjectTable<ProductMappingOptions> ProductAliasTable =
        new(Root.GetSection("Pip4b2").GetSection("ProductAliases"), section => new ProductMappingOptions
        {
            StorageLocation = section["StorageLocation"],
            IntelUom = section["IntelUom"],
            IntelUomConversionFactor = int.Parse(section["IntelUomConversionFactor"])
        });

    public static readonly HashSet<string> InScopePartNumbers = ProductAliasTable.GetKeys().ToHashSet();


    // Constants
    public static readonly string DateTimeStringFormat = "yyyyMMddThhmmss.fffZ";
    // Test Env
    public static readonly bool ServiceContentOverride = Convert.ToBoolean(Root["TestEnvSettings:ServiceContentOverride"]);
    public static readonly string PathToOverrideFile = Root["TestEnvSettings:PathToOverrideFile"];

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