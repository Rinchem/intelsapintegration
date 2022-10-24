using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using ChemStarEmailHelper;
using IntelSap.AdvanceShipmentNotification.Wms;
using IntelSap.Common.ReservationId;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;

namespace IntelSap.AdvanceShipmentNotification;

/// <summary>
/// When a Rinchem Quickshipper order is created, we send an Advanced Shipment Notification(3B2) to Intel.
/// They will receive this and respond with a Shipping Order Request(3B12R). This request contains a
/// reservation #, to which we send the 3B2 again but with this reservation # attached to it for final confirmation.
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
                .WriteTo.File(Configuration.DebugLogsFilePath, retainedFileCountLimit: 5, rollingInterval: RollingInterval.Day)
                .WriteTo.File(Configuration.LogsFilePath, LogEventLevel.Information, retainedFileCountLimit: 5, rollingInterval: RollingInterval.Day)
                .WriteTo.Console(LogEventLevel.Debug)
                .CreateLogger();
        }
        catch (Exception e)
        {
            Console.WriteLine(@$"Logger initialization failed. Program stopped. {e.Message} {e.StackTrace}");
            return;
        }

        // Configure our email controller.
        var emailOptions = Configuration.EmailOptions;
        IEmailController emailer = new EmailController(emailOptions);

        try
        {
            // Dev-Environment detected.
            Log.Information($"Environment detected: {Configuration.Environment}");

            // Setup connection to ActivityBoard database.
            var activityBoardDb = SetupActivityBoardDb();

            // Configure connection to ReservationId database.
            IReservationIdDb reservationDb = new ReservationIdDb(Configuration.ReservationIdDbConnection);

            // Configure connection to Wms database.
            IWmsOrdersAccessor wmsDb = new WmsOrdersAccessor(Configuration.WmsDbConnection, Configuration.IsFinal3B2);

            // Log ProgramStatus entry.
            activityBoardDb.CreateProgramStatusEntry(new ProgramStatus("Launching", "Beginning Advance Shipment Notification Processing."));

            AdvanceShipmentProcessor advanceShipmentProcessor = new(
                emailer,
                wmsDb,
                activityBoardDb,
                Configuration.IsFinal3B2,
                reservationDb,
                Configuration.WmsOrderLimit,
                Configuration.WmsLookBackInHours
            );

            advanceShipmentProcessor.Start();
        }
        catch (Exception e)
        {
            const string msg = "Unhandled exception encountered while attempting to generate 3B2.";
            Log.Error(e, msg);
            emailer.TrySendTechnicalSupportEmail(msg);
        }
    }

    private static DbController SetupActivityBoardDb()
    {
        var optionsBuilder = new DbContextOptionsBuilder();
        optionsBuilder.UseSqlite(Configuration.ActivityBoardDbConnection);
        var activityBoardDb = new DbController(optionsBuilder.Options);
        activityBoardDb.MigrateDatabase();
        Log.Debug($"Connected to SQLite DB at: {Configuration.ActivityBoardDbConnection}");

        return activityBoardDb;
    }
}