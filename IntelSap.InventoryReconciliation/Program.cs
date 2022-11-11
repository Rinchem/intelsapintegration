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
    // TODO - Sorry I swear I had done this to your PIP project. But you can remove these 2 arguments and all
    // functionality related to ServiceContent override. (Removed here, from AppSettings, and from Configuration.cs. 
    inventoryReconciliationService.ProcessPayload(Configuration.ServiceContentOverride,Configuration.PathToOverrideFile);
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

/* TODO - Mostly just semantics but the results this method returns and actual
 * name of method are slightly misleading. If TrySetupLogger fails, then it actually returns true.
 * Since the 'Try' is just a supporting part of the method name, it becomes more apparent when you read
 * If (SetupLogger) return; 
 * Which seems little confusing to exit when you have just setup the logger.
 * 
 * I would swap the return values and rewrite the var so it makes little more sense.(i.e. isLoggerSetup),
 * or since this is the only time the var is used maybe just do away with the variable all together and rename method?
*/ 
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