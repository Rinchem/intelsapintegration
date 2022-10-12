using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using ChemStarEmailHelper;
using IntelSap.PurchaseOrderConfirmation.DataAccessor.Wms;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;

namespace IntelSap.PurchaseOrderConfirmation;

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

            // Setup connection to ActivityBoard database.
            var activityBoardDbController = SetupActivityBoardDbController();

            // Configure connection to Wms database.
            IWmsOrdersAccessor wmsDbController = new WmsOrdersAccessor(Configuration.WmsConnection);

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

    private static DbController SetupActivityBoardDbController()
    {
        var optionsBuilder = new DbContextOptionsBuilder();
        optionsBuilder.UseSqlite(Configuration.ActivityBoardConnection);
        var activityBoardDbController = new DbController(optionsBuilder.Options);
        activityBoardDbController.MigrateDatabase();
        Log.Debug($"Connected to SQLite DB at: {Configuration.ActivityBoardConnection}");

        return activityBoardDbController;
    }
}