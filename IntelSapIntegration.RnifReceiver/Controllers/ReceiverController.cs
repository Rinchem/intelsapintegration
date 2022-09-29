using ChemStarEmailHelper;
using IntelSapIntegration.RnifReceiver.Rnif;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace IntelSapIntegration.RnifReceiver.Controllers;

[ApiController]
[Route("/")]
public class ReceiverController : ControllerBase
{
    [HttpPost]
    public void Post()
    {
        IEmailController emailController = new EmailController(Configuration.EmailOptions);

        try
        {
            Log.Information("Client connected.");
            ReceiverServer server = new(HttpContext, emailController);
            server.ProcessMessage();
        }
        catch (Exception ex)
        {
            const string msg = "Unhandled exception encountered in RnifReceiver api.";
            Log.Error(ex, msg);
            emailController.SendTechnicalSupportEmail(msg);
        }
    }
}