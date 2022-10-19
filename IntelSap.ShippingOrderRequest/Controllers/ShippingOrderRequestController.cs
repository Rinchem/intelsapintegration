using ChemStarDatabaseHelper.Database;
using ChemStarEmailHelper;
using IntelSap.Common.ReservationId;
using IntelSap.ShippingOrderRequest.Request;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IntelSap.ShippingOrderRequest.Controllers;

[ApiController]
[Route("/")]
public class ShippingOrderRequestController : ControllerBase
{
    // POST
    [HttpPost]
    public void Post()
    {
        Log.Information("Client connected. Receiving 3B12 Shipping Order Request.");

        // Setup the email handler.
        IEmailController emailController = new EmailController(Configuration.EmailOptions);

        try
        {
            // Setup connection to ActivityBoard database.
            var activityBoardDbController = SetupActivityBoardDbController();
            // Setup connection to ReservationId database.
            IReservationIdDbController reservationDbController = new ReservationIdDbController(Configuration.ReservationIdStorageConnection);

            Request3B12RServer server = new(HttpContext, emailController, activityBoardDbController, reservationDbController);
            server.ProcessRequest();
        }
        catch (Exception ex)
        {
            const string msg = "Unhandled exception encountered while processing 3B12R request.";
            Log.Error(ex, msg);
            emailController.TrySendExceptionEmail(ex, msg);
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