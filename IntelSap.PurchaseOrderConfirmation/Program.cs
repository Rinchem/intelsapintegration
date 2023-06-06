using ChemStarDatabaseHelper.Database;
using ChemStarEmailHelper;
using ChemStarWmsDataHelper;
using IntelSap.Common.Outbound.Sender;
using IntelSap.Common.PurchaseOrderDatabase;
using IntelSap.PurchaseOrderConfirmation.WmsDataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

namespace IntelSap.PurchaseOrderConfirmation;

/// <summary>
///     Intel acquires PO information from vendor and alerts Rinchem.
///     Then, when shipments and product is received at Rinchem,
///     a Goods Receipt (4B2) notice as a confirmation is issued.
/// </summary>
internal class Program
{
    private static object? _timer;

    private static void Main(string[] args)
    {
        SetUpLogger();
        Log.Information($"Environment detected: {Configuration.Environment}");
        var emailController = SetUpEmailController();
        var serviceProvider = SetUpServiceProvider(args, emailController);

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
                scope.ServiceProvider.GetRequiredService<PurchaseOrderConfirmationService>().Start();

                isRunning = false;
            }, null, 0, Configuration.TimerInterval);

            // Keep the integration running.
            var kill = false;
            while (!kill)
            {
                var input = Console.ReadLine() ?? "";
                if (input == "fin")
                {
                    kill = true;
                }
            }
        }
        catch (Exception e)
        {
            var msg = "Unhandled exception encountered while attempting to start the service.";
            Log.Error(e, msg);
            emailController.TrySendExceptionEmail(e, msg);
            throw;
        }
    }

    private static void SetUpLogger()
    {
        try
        {
            // Setup logger.
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(Configuration.DebugLogsFilePath, retainedFileCountLimit: 31,
                    rollingInterval: RollingInterval.Day)
                .WriteTo.File(Configuration.LogsFilePath, LogEventLevel.Information, retainedFileCountLimit: 31,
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

    private static EmailController SetUpEmailController()
    {
        try
        {
            // Configure our email controller.
            var emailOptions = Configuration.EmailOptions;
            var emailController = new EmailController(emailOptions);
            return emailController;
        }
        catch (Exception e)
        {
            Log.Error(e, "Failed to set up email controller");
            throw;
        }
    }

    private static IServiceProvider SetUpServiceProvider(string[] args, EmailController emailController)
    {
        IServiceProvider serviceProvider;
        try
        {
            // Setup connection to ActivityBoard database.
            var activityBoardDbController = SetupActivityBoardDbController();

            //Register all of our services
            serviceProvider = Host.CreateDefaultBuilder(args)
                .ConfigureServices((_, services) =>
                    services
                        .AddSingleton<IEmailController>(_ => emailController)
                        .AddSingleton<IDbController>(_ => activityBoardDbController)
                        .AddDbContext<WmsDbContext>(o => { o.UseSqlServer(Configuration.WmsConnection); })
                        .AddDbContext<PurchaseOrderDbContext>(o =>
                        {
                            o.UseSqlite(Configuration.PurchaseOrderDatabaseConnectionString);
                        })
                        .AddSingleton(_ => Configuration.PipOptions)
                        .AddScoped<IWmsOrdersAccessor, WmsOrdersAccessor>()
                        .AddScoped<IPipSender, PipSender>()
                        .AddScoped<WmsOrderProcessor>()
                        .AddScoped(_ => new PurchaseOrderConfirmationService.Options(Configuration.OrderLimit))
                        .AddScoped<PurchaseOrderConfirmationService>()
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