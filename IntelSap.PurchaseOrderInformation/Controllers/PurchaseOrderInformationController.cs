using ChemStarEmailHelper;
using IntelSap.Common.Inbound;
using IntelSap.PurchaseOrderInformation._3A13.Models;
using IntelSap.PurchaseOrderInformation.Request;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace IntelSap.PurchaseOrderInformation.Controllers;

[ApiController]
[Route("/")]
public class PurchaseOrderInformationController : ControllerBase
{
    private const string PipName = "Purchase Order Information (3A13)";
    private readonly InboundPipService<PurchaseOrderInformationNotification> _purchaseOrderService;
    private readonly IEmailController _emailController;

    public PurchaseOrderInformationController(
        InboundPipService<PurchaseOrderInformationNotification> purchaseOrderService,
        IEmailController emailController
    )
    {
        _purchaseOrderService = purchaseOrderService;
        _emailController = emailController;
    }

    [HttpGet]
    public string Get()
    {
        try
        {
            Log.Information($"POST: {PipName}");
            return "Okay";
        }
        catch (Exception e)
        {
            const string message = "Something went wrong in the API controller.";
            Log.Error(e, message);
            return "Nokay";
        }
    }

    [HttpPost]
    public void Post()
    {
        Log.Information($"POST: {PipName}");

        try
        {
            var pip3A13Request = new Request3A13(HttpContext);
            _purchaseOrderService.ProcessRequest(pip3A13Request);
        }
        catch (Exception e)
        {
            const string message = "Something went wrong in the API controller.";
            Log.Error(e, message);
            _emailController.TrySendExceptionEmail(e, message);
        }
    }

    [HttpPost]
    [Route("/xml")]
    public IActionResult Post2()
    {
        Log.Information($"POST: {PipName}");

        try
        {
            var pip3A13Request = new Pip3A13XmlRequest(HttpContext);
            var resultMessage = _purchaseOrderService.ProcessRequest(pip3A13Request);

            if (string.IsNullOrEmpty(resultMessage)) return Ok("Pip has processed successfully");
            return BadRequest(resultMessage);
        }
        catch (Exception e)
        {
            const string message = "Something went wrong in the API controller.";
            Log.Error(e, message);
            _emailController.TrySendExceptionEmail(e, message);
            return BadRequest(message + " " + e.Message);
        }
    }
}