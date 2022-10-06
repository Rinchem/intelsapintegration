using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using ChemStarEmailHelper;
using IntelSapIntegration.PurchaseOrderConfirmation.Database.ActivityBoard;
using IntelSapIntegration.PurchaseOrderConfirmation.Database.Wms;
using Serilog;
using Serilog.Events;

namespace IntelSapIntegration.PurchaseOrderConfirmation;

/// <summary>
/// Intel acquires PO information from vendor and alerts Rinchem.
/// Then, when shipments and product is received at Rinchem,
/// a Goods Receipt (4B2) notice as a confirmation is issued.
/// </summary>
internal class Program
{
    private static void Main(string[] args)
    {
        try
        {
            // Setup logger.
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(Configuration.DebugLogsFilePath, retainedFileCountLimit: 5,
                    rollingInterval: RollingInterval.Day)
                .WriteTo.File(Configuration.LogsFilePath, LogEventLevel.Information, retainedFileCountLimit: 5,
                    rollingInterval: RollingInterval.Day)
                .WriteTo.Console(LogEventLevel.Debug)
                .CreateLogger();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Logger initialization failed. Program stopped. \n {e.StackTrace} {e.InnerException}");
            return;
        }

        // Configure our email controller.
        var emailOptions = Configuration.EmailOptions;
        IEmailController emailController = new EmailController(emailOptions);

        try
        {
            // Dev-Environment detected.
            Log.Information($"Environment detected: {Configuration.Environment}");

            // Configure connection to ActivityBoard database.
            var activityBoardDbController = new ActivityBoard().ConnectToDatabase(Configuration.ActivityBoardConnection);

            // Configure connection to Wms database.
            IWmsOrdersController wmsDbController = new WmsOrdersController(Configuration.WmsConnection);

            // Log ProgramStatus entry.
            activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Launching", "Beginning Shipment Receipt Processing."));

            ShipmentReceiptProcessor shipmentReceiptProcessor = new(
                emailController,
                wmsDbController,
                activityBoardDbController,
                Configuration.OrderLimit);

            shipmentReceiptProcessor.Start();
        }
        catch (Exception e)
        {
            var msg = "Unhandled exception encountered while attempting to generate 4B2.";
            Log.Error(e, msg);
            emailController.TrySendExceptionEmail(e, msg);
        }
    }
}