using ChemStarCommon.Exceptions;
using Serilog;

namespace PurchaseOrderInformation.Request;

public class RequestController
{
    private readonly IRequest _request;

    public RequestController(IRequest request) => _request = request;

    public string GetRequestContents()
    {
        try
        {
            var requestContents = _request.Parse();
            Log.Debug($"Service Content:\n{requestContents}\n");
            return requestContents;
        }
        catch (ChemStarTechnicalException e)
        {
            throw new ChemStarTechnicalException(e.Message, e);
        }
    }

    public string SendResponse()
    {
        try
        {
            _request.BuildResponse();
            var responseContents = _request.SendResponse();
            Log.Debug("Response sent.");
            return responseContents;
        }
        catch (ChemStarTechnicalException e)
        {
            throw new ChemStarTechnicalException(e.Message, e);
        }
    }
}