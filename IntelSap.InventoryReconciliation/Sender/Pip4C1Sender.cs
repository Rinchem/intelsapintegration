using ChemStarCommon.Exceptions;
using IntelSap.Common.Outbound;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.InventoryReconciliation.Sender;

internal class Pip4C1Sender : ISender<Rnifsender>
{
    private Rnifsender _sender = new();

    public string Send()
    {
        try
        {
            Log.Debug("Sending RNIF post request.");
            _sender.Post();
            return _sender.ReplyData;
        }
        catch (Exception e)
        {
            throw new ChemStarDataException("RNIF post failed for Pip4C1.", e);
        }
    }

    public Rnifsender Build(string content)
    {
        try
        {
            Log.Debug("Building RNIF sender.");
            _sender = new Rnifsender();
            _sender = SetContent(_sender, content);
            _sender = SetSslServerAuthentication(_sender);
            // TODO: Include Jason's general sender
            return _sender;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to build RNIF sender.", e);
        }
    }

    private static Rnifsender SetContent(Rnifsender sender, string content)
    {
        sender.ResponseType = RnifsenderResponseTypes.rtAsync;
        sender.ServiceContent = content;
        return sender;
    }

    private static Rnifsender SetSslServerAuthentication(Rnifsender sender)
    {
        sender.OnSSLServerAuthentication += AcceptCertificate;
        return sender;
    }

    private static void AcceptCertificate(object o, RnifsenderSSLServerAuthenticationEventArgs e) =>
        e.Accept = true; // Blindly accept certificate
}