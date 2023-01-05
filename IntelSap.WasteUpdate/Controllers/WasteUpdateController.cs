using ChemStarEmailHelper;
using IntelSap.WasteUpdate._4C1;
using Microsoft.AspNetCore.Mvc;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.WasteUpdate.Controllers;

[ApiController]
[Route("/")]
public class WasteUpdateController : ControllerBase
{
    private const string PipName = "Waste Update (4C1)";

    [HttpPost]
    public void Post()
    {
        Log.Information($"POST: {PipName}");
        var emailController = new EmailController(Configuration.EmailOptions);

        try
        {
            var wasteUpdateService = Inbound4C1ServiceBuilder.Build4C1Controller(emailController);
            var wasteRequest = new Pip4C1RnifRequest(new Rnifreceiver(HttpContext));
            wasteUpdateService.ProcessRequest(wasteRequest);
        }
        catch (Exception e)
        {
            const string message = "Something went wrong in the API controller.";
            Log.Error(e, message);
            emailController.TrySendExceptionEmail(e, message);
        }
    }
}