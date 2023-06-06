using ChemStarCommon.Exceptions;
using IntelSap.Common.Inbound;
using Serilog;

namespace IntelSap.PurchaseOrderInformation.Request;

public class Pip3A13XmlRequest : IRequest
{
    private readonly HttpContext _context;

    public Pip3A13XmlRequest(HttpContext context)
    {
        _context = context;
    }

    public string Parse()
    {
        try
        {
            Log.Debug("Parsing request contents.");
            var request = _context.Request;
            var stream = new StreamReader(request.Body);
            var body = stream.ReadToEndAsync().Result;
            return body;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to parse request from HttpContext.", e);
        }
    }
}