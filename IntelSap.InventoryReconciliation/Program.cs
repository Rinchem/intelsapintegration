using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using IntelSap.InventoryReconciliation;
using Serilog;
using Serilog.Events;

IEmailController emailController = new EmailController(Configuration.EmailOptions);

var loggerSetupFailed = TrySetupLogger();
if (loggerSetupFailed) return;

try
{
    Log.Information($"***** {Configuration.Environment} ENVIRONMENT DETECTED *****");
    Log.Information("----- Process for Intel SAP Inventory Reconciliation Started -----");
    var inventoryReconciliationService = Outbound4C1ServiceBuilder.Build(emailController);
    inventoryReconciliationService.ProcessPayload(
        Configuration.ServiceContentOverride,
        Configuration.PathToOverrideFile);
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

static bool TrySetupLogger()
{
    try
    {
        if (Configuration.DebugLogsFilePath == null || Configuration.LogsFilePath == null)
        {
            Console.WriteLine("Logger initialization failed. One of the log file paths is null.");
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