using ChemStarCommon.Exceptions;
using IntelSap.Common.Inbound;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.WasteUpdate._4C1;

public class Pip4C1RnifRequest : IRequest
{
    private readonly Rnifreceiver _receiver;

    public Pip4C1RnifRequest(Rnifreceiver receiver) => _receiver = receiver;

    public string Parse()
    {
        Log.Debug("Parsing request contents.");
        try
        {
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