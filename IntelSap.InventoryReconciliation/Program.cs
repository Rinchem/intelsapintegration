using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using Serilog;
using Serilog.Events;

namespace IntelSap.InventoryReconciliation;

internal class Program
{
    private static object? _timer;

    private static void Main(string[] args)
    {
        var emailController = new EmailController(Configuration.EmailOptions);
        if (!TrySetupLogger()) return;

        try
        {
            Log.Information($"***** {Configuration.Environment} ENVIRONMENT DETECTED *****");
            Log.Information("----- Process for Intel SAP Inventory Reconciliation Started -----");

            //Commented out code below as it is currently setup with Task Scheduler, but may revert to timer in the future.
            //// Setup timer function to rerun based on timer configurable interval from AppSettings.
            //var isRunning = false;
            //_timer = new Timer(_ =>
            //{
            //    if (isRunning)
            //    {
            //        Log.Information("Current process hasn't finished skipping this run.");
            //        return;
            //   }
            //    isRunning = true;

                var inventoryReconciliationService = Outbound4C1ServiceBuilder.Build(emailController);
                inventoryReconciliationService.ProcessPayload();

            //    isRunning = false;
            //}, null, 0, Configuration.TimerInterval);

            //// Keep the integration running.
            //var kill = false;
            //while (!kill)
            //{
            //    var input = Console.ReadLine() ?? "";
            //    if (input == "fin")
            //    {
            //        kill = true;
            //    }
            //}
        }
        catch (ChemStarTechnicalException e)
        {
            const string message = "Program ended prematurely, see logs for details.";
            Log.Error(e, message);
            emailController.TrySendExceptionEmail(e, message);
        }
        catch (Exception e)
        {
            const string message = "Unhandled exception encountered.";
            Log.Error(e, message);
            emailController.TrySendExceptionEmail(e, message);
        }
    }

    static bool TrySetupLogger()
    {
        try
        {
            if (Configuration.DebugLogsFilePath == null || Configuration.LogsFilePath == null)
            {
                Console.WriteLine("Logger initialization failed. One of the log file paths is null.");
                return false;
            }

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(Configuration.DebugLogsFilePath, retainedFileCountLimit: 31,
                    rollingInterval: RollingInterval.Day)
                .WriteTo.File(Configuration.LogsFilePath, LogEventLevel.Information,
                    retainedFileCountLimit: 31, rollingInterval: RollingInterval.Day)
                .WriteTo.Console(LogEventLevel.Debug)
                .CreateLogger();
        }
        catch (Exception e)
        {
            Console.WriteLine(
                $@"Logger initialization failed. Program stopped. {e.Message} {e.StackTrace}");
            return false;
        }

        return true;
    }
}