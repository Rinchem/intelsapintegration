using IntelSap.Common.Inbound;
using Serilog;

namespace IntelSap.WasteUpdate._4C1;

public class Pip4C1XmlRequest : IRequest
{
    private readonly string _xml;

    public Pip4C1XmlRequest(string xml) => _xml = xml;

    public string Parse()
    {
        Log.Debug("Parsing request contents.");
        return _xml;
    }
}