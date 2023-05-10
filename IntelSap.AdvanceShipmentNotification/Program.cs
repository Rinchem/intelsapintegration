using ChemStarDatabaseHelper.Database;
using ChemStarEmailHelper;
using IntelSap.AdvanceShipmentNotification.Simple3B2Payload;
using IntelSap.AdvanceShipmentNotification.Wms;
using IntelSap.Common.Outbound.Sender;
using IntelSap.Common.PurchaseOrderDatabase;
using IntelSap.Common.ReservationId;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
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
    private static object? _timer;

    private static void Main(string[] args)
    {
        var config = new Configuration();
        SetUpLogger(config);
        Log.Information($"Environment detected: {config.Environment}");
        var emailer = SetUpEmailController(config);
        var serviceProvider = SetUpServiceProvider(args, config, emailer);

        try
        {
            // Setup timer function to rerun based on timer configurable interval from AppSettings.
            var isRunning = false;
            _timer = new Timer(_ =>
            {
                if (isRunning)
                {
                    Log.Information("Current process hasn't finished skipping this run.");
                    return;
                }
                isRunning = true;

                using var scope = serviceProvider.CreateScope();
                scope.ServiceProvider.GetRequiredService<AdvanceShipmentProcessor>().Start();

                isRunning = false;
            }, null, 0, config.TimerInterval);

            // Keep the integration running.
            var kill = false;
            while (!kill)
            {
                var input = Console.ReadLine() ?? "";
                if (input == "fin")
                    kill = true;
                else if (!string.IsNullOrEmpty(input))
                    try
                    {
                        Log.Information($"Direct process order {input} has started.");
                        using var scope = serviceProvider.CreateScope();
                        scope.ServiceProvider.GetRequiredService<AdvanceShipmentProcessor>()
                            .ProcessAndRecordOrder(input);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, $"Failed to direct process order {input}.");
                    }
            }
        }
        catch (Exception e)
        {
            var msg = "Unhandled exception encountered while attempting to start the service.";
            Log.Error(e, msg);
            emailer.TrySendExceptionEmail(e, msg);
            throw;
        }
    }

    private static void SetUpLogger(Configuration config)
    {
        try
        {
            // Setup logger.
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(config.DebugLogsFilePath, retainedFileCountLimit: 31,
                    rollingInterval: RollingInterval.Day)
                .WriteTo.File(config.LogsFilePath, LogEventLevel.Information, retainedFileCountLimit: 31,
                    rollingInterval: RollingInterval.Day)
                .WriteTo.Console(LogEventLevel.Debug)
                .CreateLogger();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Logger initialization failed. Program stopped. \n {e.StackTrace} {e.InnerException}");
            throw;
        }
    }

    private static EmailController SetUpEmailController(Configuration config)
    {
        try
        {
            // Configure our email controller.
            var emailOptions = config.EmailOptions;
            var emailController = new EmailController(emailOptions);
            return emailController;
        }
        catch (Exception e)
        {
            Log.Error(e, "Failed to set up email controller");
            throw;
        }
    }

    private static IServiceProvider SetUpServiceProvider(string[] args, Configuration config,
        EmailController emailController)
    {
        IServiceProvider serviceProvider;
        try
        {
            // Setup connection to ActivityBoard database.
            var activityBoardDbController = SetupActivityBoardDb(config);

            // Configure connection to ReservationId database.
            IReservationIdDb reservationDb = new ReservationIdDb(config.ReservationIdDbConnection);

            // Configure connection to Wms database.
            IWmsOrdersAccessor wmsDb = new WmsOrdersAccessor(config.WmsDbConnection, config.IsFinal3B2);

            // Log ProgramStatus entry.
            //activityBoardDb.CreateProgramStatusEntry(new ProgramStatus("Launching", "Beginning Advance Shipment Notification Processing."));

            //Register all of our services
            serviceProvider = Host.CreateDefaultBuilder(args)
                .ConfigureServices((_, services) =>
                    services
                        .AddSingleton<Configuration>()
                        .AddSingleton<IEmailController>(_ => emailController)
                        .AddSingleton<IDbController>(_ => activityBoardDbController)
                        .AddSingleton(_ => reservationDb)
                        .AddDbContext<PurchaseOrderDbContext>(o => { o.UseSqlite(config.PurchaseOrderDbConnection); })
                        .AddScoped<IPipSender>(x => ActivatorUtilities.CreateInstance<PipSender>(x, config.PipOptions))
                        .AddScoped(_ => wmsDb)
                        .AddScoped<WmsOrderProcessor>()
                        .AddScoped<Simple3B2Builder>()
                        .AddScoped<AdvanceShipmentProcessor>()
                )
                .Build()
                .Services;
        }
        catch (Exception e)
        {
            var msg = "Unhandled exception encountered while attempting initialize services.";
            Log.Error(e, msg);
            emailController.TrySendExceptionEmail(e, msg);
            throw;
        }

        return serviceProvider;
    }

    private static DbController SetupActivityBoardDb(Configuration config)
    {
        var optionsBuilder = new DbContextOptionsBuilder();
        optionsBuilder.UseSqlite(config.ActivityBoardDbConnection);
        var activityBoardDb = new DbController(optionsBuilder.Options);
        activityBoardDb.MigrateDatabase();
        Log.Debug($"Connected to SQLite DB at: {config.ActivityBoardDbConnection}");

        return activityBoardDb;
    }
}