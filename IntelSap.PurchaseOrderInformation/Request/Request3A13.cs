using ChemStarCommon.Exceptions;
using IntelSap.Common.Inbound;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.PurchaseOrderInformation.Request;

public class Request3A13 : IRequest
{
    private readonly Rnifreceiver _receiver;

    private Rnifsender _sender = new();

    public Request3A13(HttpContext context)
    {
        _receiver = new Rnifreceiver(context);
    }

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