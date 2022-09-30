using ChemStarDatabaseHelper.Database;
using ChemStarEmailHelper;
using IntelSapIntegration.PurchaseOrderConfirmation.Database.ActivityBoard;
using Microsoft.EntityFrameworkCore;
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

        // Initialize our email controller.
        var emailOptions = Configuration.EmailOptions;
        IEmailController emailController = new EmailController(emailOptions);

        try
        {
            // Dev-Environment detected.
            Log.Information($"Environment detected: {Configuration.Environment}");

            // Configure status monitoring database.
            ActivityBoard activityBoard = new();
            var activityBoardDbController = activityBoard.ConnectToDatabase(Configuration.ActivityBoardConnection);

            ShipmentReceiptProcessor shipmentReceiptProcessor = new(emailController, Configuration.WmsConnectionString, activityBoardDbController);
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