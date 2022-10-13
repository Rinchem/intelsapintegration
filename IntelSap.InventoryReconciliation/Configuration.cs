using Microsoft.Extensions.Configuration;

namespace IntelSap.InventoryReconciliation;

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

    // Database
    public static readonly string WmsConnectionString =
        Root["WmsServerOptions:ConnectionString"]
        ?? throw new Exception("WMS connection string is null in Configuration.");

    public static readonly string ActivityBoardConnectionString =
        Root["ActivityBoardOptions:ConnectionString"]
        ?? throw new Exception("Activity Board connection string is null in Configuration.");

    // Api
    public static readonly string? RnifEndpoint = Root["Api:RnifEndpoint"];

    // SKU to watch for
    public static readonly string[] SkuList =
        Root["SkuList"]?.Split(',')
        ?? throw new Exception("List of SKUs is null in Configuration file.");

    // Timer Interval
    public static readonly int ServerTimerInterval = Convert.ToInt32(Root["Server:TimerInterval"]);

    // Constants
    public static readonly string? FromGlobalPartnerRoleClassificationCode =
        Root["Pip4C1:FromGlobalPartnerRoleClassificationCode"];

    public static readonly string? FromGlobalSupplyChainCode =
        Root["Pip4C1:FromGlobalSupplyChainCode"];

    public static readonly string? FromGlobalPartnerClassificationCode =
        Root["Pip4C1:FromGlobalPartnerClassificationCode"];

    public static readonly string? GlobalDocumentFunctionCode =
        Root["Pip4C1:GlobalDocumentFunctionCode"];

    public static readonly string? InventoryProprietaryDomainIdentifier1 =
        Root["Pip4C1:InventoryProprietaryDomainIdentifier1"];

    public static readonly string? InventoryProprietaryDomainIdentifier2 =
        Root["Pip4C1:InventoryProprietaryDomainIdentifier2"];

    public static readonly string? InventoryProprietaryIdentifierAuthority =
        Root["Pip4C1:InventoryProprietaryIdentifierAuthority"];

    public static readonly string? InventoryGlobalPartnerClassificationCode =
        Root["Pip4C1:InventoryGlobalPartnerClassificationCode"];

    public static readonly string? ToContactName =
        Root["Pip4C1:ToContactName"];

    public static readonly string? ToGlobalPartnerRoleClassificationCode =
        Root["Pip4C1:ToGlobalPartnerRoleClassificationCode"];

    public static readonly string? ToGlobalSupplyChainCode =
        Root["Pip4C1:ToGlobalSupplyChainCode"];

    public static readonly string? ToGlobalPartnerClassificationCode =
        Root["Pip4C1:ToGlobalPartnerClassificationCode"];

    public static readonly string? RinchemDuns = Root["Pip4C1:RinchemDuns"];
    public static readonly string? IntelDuns = Root["Pip4C1:IntelDuns"];

    // Rnifsender
    public static readonly bool ActionMessage = Convert.ToBoolean(Root["ActionMessage"]);
    public static readonly bool SignalMessage = Convert.ToBoolean(Root["SignalMessage"]);
    public static readonly bool ReplyMessage = Convert.ToBoolean(Root["ReplyMessage"]);

    public static readonly int OrderLimit = Convert.ToInt32(Root["Configuration:OrderLimit"]);

    // Cert handling
    public static readonly string? SigningCertificate = Root["Certificates:SigningCertificate"];
    public static readonly string? PrivateKeyPassword = Root["Certificates:PrivateKeyPassword"];

    // Headers
    public static readonly string? StandardName = Root["Headers:Preamble:StandardName"];
    public static readonly string? StandardVersion = Root["Headers:Preamble:StandardVersion"];
    public static readonly bool SecureTransportRequired = Convert.ToBoolean(Root["Headers:Delivery:SecureTransportRequired"]);
    public static readonly string? MessageReceiverId = Root["Headers:Delivery:MessageReceiverId"];
    public static readonly string? MessageSenderId = Root["Headers:Delivery:MessageSenderId"];
    public static readonly string? MessageTrackingId = Root["Headers:Delivery:MessageTrackingId"];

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