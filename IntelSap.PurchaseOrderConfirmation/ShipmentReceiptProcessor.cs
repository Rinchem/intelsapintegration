using ChemStarCommon.Exceptions;
using ChemStarCommon.ExtensionMethods;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using ChemStarEmailHelper;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common.Outbound.Sender;
using IntelSap.PurchaseOrderConfirmation._4B2;
using IntelSap.PurchaseOrderConfirmation.WmsDataAccess;
using Newtonsoft.Json;
using Serilog;

namespace IntelSap.PurchaseOrderConfirmation;

public class ShipmentReceiptProcessor
{
    private readonly IEmailController _emailController;
    private readonly IWmsOrdersAccessor _wmsOrdersController;
    private readonly IDbController _activityBoardDbController;
    private readonly int _orderLimit;
    private bool _didFailuresOccur;

    /// <param name="emailController">Used for handling email functionality with the EmailOptions section in AppSettings.</param>
    /// <param name="wmsOrdersController">Used for handling the functionality in communicating with the WmsDbController.</param>
    /// <param name="activityBoardDbController">
    ///     Used for handling access to the SQLite database containing monitoring logs of
    ///     program execution.
    /// </param>
    /// <param name="orderLimit"></param>
    public ShipmentReceiptProcessor(
        IEmailController emailController,
        IWmsOrdersAccessor wmsOrdersController,
        IDbController activityBoardDbController,
        int orderLimit
    )
    {
        _emailController = emailController;
        _wmsOrdersController = wmsOrdersController;
        _activityBoardDbController = activityBoardDbController;
        _orderLimit = orderLimit;
    }

    /// <summary>
    /// Contains the general flow of the program related to handling of a 4B2 PIP.
    /// </summary>
    public void Start()
    {
        Log.Information("Beginning processing of received 4B2 Purchase Orders to provide receipt of goods received.");

        // Pulls orders from WMS.
        List<WmsOrderV1> purchaseOrders;
        try
        {
            purchaseOrders = _wmsOrdersController.PullNewOrders(_orderLimit);
            Log.Debug($"Total orders found: {purchaseOrders.Count} out of order limit {_orderLimit}");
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
        {
            try
            {
                ProcessOrder(order);
            }
            catch (ChemStarTechnicalException ex)
            {
                _didFailuresOccur = true;
                Log.Error(ex, ex.Message + "\n" + ex.InnerException?.StackTrace);
                _emailController.TrySendTechnicalSupportEmail(ex.Message);
                _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Failed", ex.Message));
            }
        }
    }

    private void ProcessOrder(WmsOrderV1 order)
    {
        Log.Information($"Processing order {order.Name}");

        Log.Information(order.Serialize(Formatting.Indented));

        // Create 4B2 PIPS based on orders retrieved.
        var shipmentReceipt = Pip4B2Converter.CreatePipFromOrder(order);
        var serializedShipmentReceipt = Pip4B2Converter.ConvertPipToString(shipmentReceipt);
        Log.Information("Created PIP for order.");
        Log.Debug(serializedShipmentReceipt);

        // Send to Intel.
        IPipSender rnifSenderController = new PipSender(Configuration.PipOptions, _activityBoardDbController);
        rnifSenderController.Send(serializedShipmentReceipt);

        // Program finished, log final entry.
        var msg = _didFailuresOccur ? "4B2 run complete, with failures." : "Successful 4B2 run complete. No failures.";
        _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Completed.", msg));
    }
}