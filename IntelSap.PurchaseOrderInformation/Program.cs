using ChemStarCoreApiHelper;
using ChemStarCoreApiHelper.MovementOrder.EasyLinkImplementation;
using ChemStarEmailHelper;
using ChemStarFileHelper;
using ChemStarFileHelper.Implementation;
using IntelSap.Common;
using IntelSap.Common.Inbound;
using IntelSap.Common.PurchaseOrderDatabase;
using IntelSap.PurchaseOrderInformation;
using IntelSap.PurchaseOrderInformation._3A13;
using IntelSap.PurchaseOrderInformation._3A13.Models;
using IntelSap.PurchaseOrderInformation.Payload;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;

SetupLogger();
Log.Information($"***** {Configuration.Environment} ENVIRONMENT DETECTED *****");

var emailController = SetUpEmailController();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Add services to the container.
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    SetupAppDependencies(builder.Services);

    var app = builder.Build();

    using var scope = app.Services.CreateScope();
    using var dbContext = scope.ServiceProvider.GetService<PurchaseOrderDbContext>();
    dbContext?.Database.EnsureCreated();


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
}
catch (Exception e)
{
    const string message = "Failed to initialize app.";
    Log.Error(e, message);
    emailController.TrySendExceptionEmail(e, message);
    throw;
}


static void SetupLogger()
{
    try
    {
        if (Configuration.DebugLogsFilePath == null || Configuration.LogsFilePath == null)
            throw new Exception("Logger initialization failed. One of the log file paths is null");

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Warning)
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
        throw;
    }
}

IEmailController SetUpEmailController()
{
    try
    {
        return emailController = new EmailController(Configuration.EmailOptions);
    }
    catch (Exception e)
    {
        Log.Error(e, "Failed to initialize email controller.");
        throw;
    }
}

void SetupAppDependencies(IServiceCollection services)
{
    var activityBoardOptionsBuilder = new DbContextOptionsBuilder()
        .UseSqlite(Configuration.ActivityBoardConnectionString);

    var activityBoard = ActivityBoard.MigrateActivityBoard(activityBoardOptionsBuilder.Options);

    IFileController fileController = new LocalFileController();

    IMovementOrderController movementOrderController = new EasyLinkMovementOrderController(
        Configuration.EasyLinkCredentials,
        fileController,
        Configuration.EasyLinkPayloadDirectory);


    //Add our application services
    services.AddDbContext<PurchaseOrderDbContext>(o =>
    {
        o.UseSqlite(Configuration.PurchaseOrderDatabaseConnectionString);
    });
    services.AddSingleton(_ => activityBoard);
    services.AddSingleton(_ => emailController);
    services.AddSingleton(_ => fileController);
    services.AddSingleton(_ => movementOrderController);
    services.AddSingleton(_ => new InboundPipServiceOptions { PipName = "3A13" });
    services
        .AddScoped<IPayloadConverter<PurchaseOrderInformationNotification>, Pip3A13PayloadConverter>();
    services
        .AddScoped<IPayloadProcessor<PurchaseOrderInformationNotification>, Payload3A13Processor>();
    services
        .AddScoped<MovementOrderProcessor>();
    services
        .AddScoped<InboundPipService<PurchaseOrderInformationNotification>>();
}