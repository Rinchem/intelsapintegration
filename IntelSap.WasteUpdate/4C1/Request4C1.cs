using ChemStarCommon.Exceptions;
using IntelSap.Common.Inbound;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.WasteUpdate.Request;

public class Request4C1 : IRequest
{
    private readonly Rnifreceiver _receiver;

    public Request4C1(Rnifreceiver receiver) => _receiver = receiver;

    public string Parse()
    {
        try
        {
            Log.Debug("Parsing request contents.");
            _receiver.ReadRequest();
            _receiver.ParseHeaders();
            _receiver.ParseRequest();
            return _receiver.ServiceContent;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to parse request from HttpContext.", e);
        }
    }
}