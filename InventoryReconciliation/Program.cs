using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using Serilog;
using Serilog.Events;

namespace InventoryReconciliation;

internal class Program
{
    // ReSharper disable once NotAccessedField.Local
#pragma warning disable IDE0052 // Remove unread private members
    private static Timer? _timer; // Protects this object from the garbage collector.
#pragma warning restore IDE0052 // Remove unread private members

    private static readonly IEmailController EmailController =
        new EmailController(Configuration.EmailOptions);

    private static void Main()
    {
        var loggerSetupFailed = TrySetupLogger();
        if (loggerSetupFailed) return;

        try
        {
            Log.Information($"***** {Configuration.Environment} ENVIRONMENT DETECTED *****");

            _timer = new Timer(TimerCallback, null, 0, Configuration.ServerTimerInterval);
            Console.ReadLine();
        }
        catch (ChemStarTechnicalException e)
        {
            const string message = "Program ended prematurely, see logs for details.";
            Log.Error(e, message);
            EmailController.TrySendExceptionEmail(e, message);
        }
        catch (Exception e)
        {
            const string message = "Unhandled exception encountered.";
            Log.Error(e, message);
            EmailController.TrySendExceptionEmail(e, message);
        }
    }

    private static void TimerCallback(object? o)
    {
        Log.Information("----- Process for Intel SAP Inventory Reconciliation Started -----");
        try
        {
            var inventoryReconciliationController =
                OutboundPipControllerBuilder.Build4C1Controller(EmailController);
            inventoryReconciliationController.ProcessPayload();
        }
        catch (Exception e)
        {
            Log.Error($"Error Message: {e.Message}");
            Log.Error($"Stack Trace: {e.StackTrace}");
            EmailController.TrySendExceptionEmail(
                e, "Something went wrong in the timer callback.");
        }
    }

    private static bool TrySetupLogger()
    {
        try
        {
            if (Configuration.DebugLogsFilePath == null || Configuration.LogsFilePath == null)
            {
                Console.WriteLine(
                    "Logger initialization failed. One of the log file paths is null.");
                return true;
            }

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(Configuration.DebugLogsFilePath, retainedFileCountLimit: 5,
                    rollingInterval: RollingInterval.Day)
                .WriteTo.File(Configuration.LogsFilePath, LogEventLevel.Information,
                    retainedFileCountLimit: 5, rollingInterval: RollingInterval.Day)
                .WriteTo.Console(LogEventLevel.Debug)
                .CreateLogger();
        }
        catch (Exception e)
        {
            Console.WriteLine(
                $@"Logger initialization failed. Program stopped. {e.Message} {e.StackTrace}");
            return true;
        }

        return false;
    }
}