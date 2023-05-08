using ChemStarEmailHelper;
using IntelSap.WasteUpdate;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Serilog;
using Serilog.Events;

if (TrySetupLogger()) return;
var emailer = new EmailController(Configuration.EmailOptions);

Log.Information($"***** {Configuration.Environment} ENVIRONMENT DETECTED *****");

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.TryAddSingleton<IEmailController>(emailer);
builder.Services.TryAddScoped(_ => Inbound4C1ServiceBuilder.Build4C1Controller(emailer));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

static bool TrySetupLogger()
{
    try
    {
        if (Configuration.DebugLogsFilePath == null || Configuration.LogsFilePath == null)
        {
            Console.WriteLine("Logger initialization failed. One of the log file paths is null");
            return true;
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
        return true;
    }

    return false;
}