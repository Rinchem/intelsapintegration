using ChemStarCommon.Exceptions;
using Serilog;

namespace IntelSapCommon.Inbound;

public class RequestController
{
    private readonly IRequest _request;

    public RequestController(IRequest request) => _request = request;

    public string GetRequestContents()
    {
        try
        {
            Log.Debug("Gathering request contents.");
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
            Log.Debug("Sending response.");
            _request.BuildResponse();
            var responseContents = _request.SendResponse();
            return responseContents;
        }
        catch (ChemStarTechnicalException e)
        {
            throw new ChemStarTechnicalException(e.Message, e);
        }
    }
}