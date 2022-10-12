using ChemStarEmailHelper;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace PurchaseOrderInformation.Controllers;

[ApiController]
[Route("[controller]")]
public class PurchaseOrderInformationController : ControllerBase
{
    private const string PipName = "Purchase Order Information (3A13)"; // TODO: Inject variable?

    [HttpPost]
    public void Post()
    {
        Log.Information($"POST: {PipName}");
        var emailController = new EmailController(Configuration.EmailOptions);

        try
        {
            var inboundPipController = InboundPipControllerBuilder
                .Build3A13Controller(emailController, HttpContext);
            inboundPipController.ProcessRequest();
        }
        catch (Exception e)
        {
            const string message = "Something went wrong in the API controller.";
            Log.Error(e, message);
            emailController.TrySendExceptionEmail(e, message);
        }
    }
}