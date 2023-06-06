using ChemStarEmailHelper;
using IntelSap.Common.Inbound;
using IntelSap.WasteUpdate._4C1;
using IntelSap.WasteUpdate.Domain;
using Microsoft.AspNetCore.Mvc;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.WasteUpdate.Controllers;

[ApiController]
[Route("/")]
public class WasteUpdateController : ControllerBase
{
    private readonly IEmailController _emailer;
    private readonly InboundPipService<WasteUpdateEntity> _wasteUpdateService;

    public WasteUpdateController
    (
        IEmailController emailer,
        InboundPipService<WasteUpdateEntity> wasteUpdateService
    )
    {
        _emailer = emailer;
        _wasteUpdateService = wasteUpdateService;
    }

    [HttpPost]
    public IActionResult Post()
    {
        Log.Information("POST: Waste Update (4C1)");
        return DoAThing(new Pip4C1RnifRequest(new Rnifreceiver(HttpContext)));
    }

    [HttpPost("xml")]
    public IActionResult PostXml([FromForm] string request)
    {
        Log.Information("POST: Waste Update (4C1) [xml request body]");
        return DoAThing(new Pip4C1XmlRequest(request));
    }

    private IActionResult DoAThing(IRequest request)
    {
        try
        {
            _wasteUpdateService.ProcessRequest(request);
        }
        catch (Exception e)
        {
            const string message = "Something went wrong in the API controller.";
            Log.Error(e, message);
            _emailer.TrySendExceptionEmail(e, message);
            return StatusCode(StatusCodes.Status500InternalServerError, message);
        }

        return StatusCode(StatusCodes.Status200OK);
    }
}