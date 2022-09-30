using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using ChemStarEmailHelper;
using IntelSapIntegration.PurchaseOrderConfirmation.Database.Wms;
using IntelSapIntegration.PurchaseOrderConfirmation.Pip;
using IntelSapIntegration.PurchaseOrderConfirmation.Pip.Models._4B2;
using IntelSapIntegration.PurchaseOrderConfirmation.RNIFSender;
using Serilog;

namespace IntelSapIntegration.PurchaseOrderConfirmation;

public class ShipmentReceiptProcessor
{
    private readonly IEmailController _emailController;
    private readonly string _wmsConnection;
    private readonly DbController _activityBoardDbController;
    private readonly int _activityBoardRecordId;

    public ShipmentReceiptProcessor(IEmailController emailController, string wmsConnection, DbController activityBoardDbController)
    {
        _emailController = emailController;
        _wmsConnection = wmsConnection;
        _activityBoardDbController = activityBoardDbController;

        // Log ProgramStatus entry.
        _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Launching", "Beginning Shipment Receipt Processing."));
        _activityBoardRecordId = _activityBoardDbController.GetNewDatabaseContext().ProgramStatuses.OrderBy(record => record.Id).Last().Id;
    }

    /// <summary>
    /// Contains the general flow of the program related to handling of a 4B2 PIP.
    /// </summary>
    public void Start()
    {
        Log.Information("Beginning processing of received Purchase Orders to provide receipt of goods received.");

        // Pulls orders from WMS.
        WmsOrdersController ordersController = new(_wmsConnection);
        var purchaseOrders = ordersController.PullNewOrders();

        if (purchaseOrders == null)
        {
            var msg = "Failure to return Quickshipper orders from WMS. See logs for details.";
            _emailController.TrySendTechnicalSupportEmail(msg);
            _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Failed", msg));
            return;
        }

        // Create 4B2 PIPS based on orders retrieved.
        List<ShipmentReceiptNotification> shipmentReceipts;
        try
        {
            PipConverter converter = new(purchaseOrders);
            shipmentReceipts = converter.CreatePipsFromOrders();
        }
        catch (Exception e)
        {
            const string msg = "Failed to create 4B2 PIP(s).";
            Log.Error(e, msg);
            _emailController.TrySendExceptionEmail(e, msg);
            _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Failed", msg));
            return;
        }

        // Send shipment receipt notifications (4B2s) using RosettaNet RnifSender.
        try
        {
            var rnifSenderController = new RnifSenderController(shipmentReceipts, _activityBoardDbController);
            rnifSenderController.SendOutNotifications();
        }
        catch (Exception e)
        {
            const string msg = "Failed to successfully send out 4B2 PIP(s).";
            Log.Error(e, msg);
            _emailController.TrySendExceptionEmail(e, msg);
            _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Failed", msg));
        }
    }
}