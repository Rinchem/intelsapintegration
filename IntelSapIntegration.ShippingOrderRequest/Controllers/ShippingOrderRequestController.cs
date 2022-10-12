using ChemStarDatabaseHelper.Database;
using ChemStarEmailHelper;
using IntelSap.Common.ReservationId;
using IntelSapIntegration.ShippingOrderRequest.Database.ActivityBoard;
using IntelSapIntegration.ShippingOrderRequest.RnifReceiver;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace IntelSapIntegration.ShippingOrderRequest.Controllers
{
    [ApiController]
    [Route("/")]
    public class ShippingOrderRequestController : ControllerBase
    {
        // POST api/<ShippingOrderRequestController>
        [HttpPost]
        public void Post()
        {
            Log.Debug("Client connected. Receiving 3B12R Shipping Order Request.");

            // Setup the email handler.
            IEmailController emailController = new EmailController(Configuration.EmailOptions);

            try
            {
                // Configure connection to ActivityBoard database.
                IDbController activityBoardDbController =
                    new ActivityBoard().ConnectToDatabase(Configuration.ActivityBoardConnection);

                // Configure connection to ReservationId database.
                IReservationIdDbController reservationDbController =
                    new ReservationIdDbController(Configuration.ReservationIdStorageConnection);

                RnifReceiverServer server = new(HttpContext, emailController,
                    activityBoardDbController, reservationDbController);
                server.ProcessRequest();
            }
            catch (Exception ex)
            {
                var msg = "Unhandled exception encountered while processing 3B12R request.";
                Log.Error(ex, msg);
                emailController.TrySendTechnicalSupportEmail(msg);
            }
        }
    }
}