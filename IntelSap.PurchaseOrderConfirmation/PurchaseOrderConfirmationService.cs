using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using ChemStarEmailHelper;
using ChemStarWmsDataHelper.Models;
using IntelSap.PurchaseOrderConfirmation.WmsDataAccess;
using Serilog;

namespace IntelSap.PurchaseOrderConfirmation;

public class PurchaseOrderConfirmationService
{
    public record Options(int OrderLimit);

    private readonly IEmailController _emailController;
    private readonly IWmsOrdersAccessor _wmsOrdersController;
    private readonly IDbController _activityBoardDbController;
    private readonly WmsOrderProcessor _wmsOrderProcessor;
    private readonly Options _options;

    /// <param name="emailController">Used for handling email functionality with the EmailOptions section in AppSettings.</param>
    /// <param name="wmsOrdersController">Used for handling the functionality in communicating with the WmsDbController.</param>
    /// <param name="activityBoardDbController">
    ///     Used for handling access to the SQLite database containing monitoring logs of
    ///     program execution.
    /// </param>
    /// <param name="wmsOrderProcessor"></param>
    /// <param name="options"></param>
    public PurchaseOrderConfirmationService(
        IEmailController emailController,
        IWmsOrdersAccessor wmsOrdersController,
        IDbController activityBoardDbController,
        WmsOrderProcessor wmsOrderProcessor,
        Options options)
    {
        _emailController = emailController;
        _wmsOrdersController = wmsOrdersController;
        _activityBoardDbController = activityBoardDbController;
        _wmsOrderProcessor = wmsOrderProcessor;
        _options = options;
    }


    /// <summary>
    ///     Contains the general flow of the program related to handling of a 4B2 PIP.
    /// </summary>
    public void Start()
    {
        Log.Information("Beginning processing of received 4B2 Purchase Orders to provide receipt of goods received.");

        // Log ProgramStatus entry.
        _activityBoardDbController.CreateProgramStatusEntry(
            new ProgramStatus("Launching", "Beginning Shipment Receipt Processing.")
        );

        // Pull orders from WMS.
        List<WmsOrderV1> purchaseOrders;
        try
        {
            purchaseOrders = _wmsOrdersController.PullNewOrders(_options.OrderLimit);
            Log.Debug($"Total orders found: {purchaseOrders.Count} out of order limit {_options.OrderLimit}");
        }
        catch (Exception e)
        {
            const string msg = "Failure to return QuickShipper orders from WMS.";
            Log.Error(e, msg);
            _emailController.TrySendTechnicalSupportEmail(msg);
            _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Failed", msg));
            return;
        }

        foreach (var order in purchaseOrders)
            try
            {
                _wmsOrderProcessor.ProcessOrder(order);
            }
            catch (Exception ex)
            {
                var message = $"Failed to process order {order.Name}";
                Log.Error(ex, message);
                _emailController.TrySendExceptionEmail(ex, message);
                _activityBoardDbController.CreateProgramStatusEntry(
                    new ProgramStatus("Failed", $"{message} | {ex.Message}")
                );
            }
    }
}