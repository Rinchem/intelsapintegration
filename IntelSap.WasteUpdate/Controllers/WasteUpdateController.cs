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
    public void Post()
    {
        Log.Information("POST: Waste Update (4C1)");
        try
        {
            _wasteUpdateService.ProcessRequest(
                new Pip4C1RnifRequest(new Rnifreceiver(HttpContext)));
        }
        catch (Exception e)
        {
            const string message = "Something went wrong in the API controller.";
            Log.Error(e, message);
            _emailer.TrySendExceptionEmail(e, message);
        }
    }
}