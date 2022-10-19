using ChemStarDatabaseHelper.Database;
using ChemStarEmailHelper;
using IntelSap.Common.ReservationId;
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
        Log.Information("Client connected. Receiving 3B12R Shipping Order Request.");

        // Setup the email handler.
        IEmailController emailer = new EmailController(Configuration.EmailOptions);

        try
        {
            // Setup connection to ActivityBoard database.
            var activityBoardDb = SetupActivityBoardDb();
            // Setup connection to ReservationId database.
            IReservationIdDb reservationIdDb = new ReservationIdDb(Configuration.ReservationIdDbConnection);

            Request3B12RServer server = new(HttpContext, emailer, activityBoardDb, reservationIdDb);
            server.ProcessRequest();
        }
        catch (Exception ex)
        {
            const string msg = "Unhandled exception encountered while processing 3B12R request.";
            Log.Error(ex, msg);
            emailer.TrySendExceptionEmail(ex, msg);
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