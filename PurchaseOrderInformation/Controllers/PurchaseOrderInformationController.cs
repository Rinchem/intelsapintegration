using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace IntelSap.PurchaseOrderInformation.Controllers;

[ApiController]
[Route("[controller]")]
public class PurchaseOrderInformationController : ControllerBase
{
    private const string PipName = "Purchase Order Information (3A13)";

    [HttpPost]
    public void Post()
    {
        Log.Information($"POST: {PipName}");
        var emailController = new EmailController(Configuration.EmailOptions);

        try
        {
            var purchaseOrderService = Inbound3A13ServiceBuilder
                .Build3A13Controller(emailController, HttpContext);
            purchaseOrderService.ProcessRequest();
        }
        catch (ChemStarTechnicalException e)
        {
            Log.Error(e, e.Message);
            emailController.TrySendTechnicalSupportEmail(e.Message);
        }
        catch (Exception e)
        {
            const string message = "Something went wrong in the API controller.";
            Log.Error(e, message);
            emailController.TrySendExceptionEmail(e, message);
        }
    }
}