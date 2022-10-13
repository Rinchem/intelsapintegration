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
            _sender = BuildHeader(_sender);
            _sender = SetContent(_sender, content);
            _sender = SetSslServerAuthentication(_sender);
            _sender = SetCertificateHandling(_sender);
            _sender = SetEndpoint(_sender);
            return _sender;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to build RNIF sender.", e);
        }
    }

    private static Rnifsender BuildHeader(Rnifsender sender)
    {
        // Preamble Header
        sender.StandardName = Configuration.StandardName;
        sender.StandardVersion = Configuration.StandardVersion;

        // Delivery Header
        sender.SecureTransportRequired = Configuration.SecureTransportRequired;
        sender.MessageDateTime = DateTime.Now.ToString("yyyyMMddThhmmss.sssZ");
        sender.MessageReceiverId = Configuration.MessageReceiverId;
        sender.MessageSenderId = Configuration.MessageSenderId;
        sender.MessageTrackingId = Configuration.MessageTrackingId + sender.MessageDateTime;

        // Service Header
        sender.ActionMessage = Configuration.ActionMessage;
        sender.SignalMessage = Configuration.SignalMessage;
        sender.ReplyMessage = Configuration.ReplyMessage;

        return sender;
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

    private static Rnifsender SetCertificateHandling(Rnifsender sender)
    {
        // Sign the data with our private key.
        sender.SignerCert = new Certificate(
            CertStoreTypes.cstPFXFile,
            Configuration.SigningCertificate,
            Configuration.PrivateKeyPassword,
            "*");
        return sender;
    }

    private static Rnifsender SetEndpoint(Rnifsender sender)
    {
        sender.URL = Configuration.RnifEndpoint;
        return sender;
    }

    private static void AcceptCertificate(object o, RnifsenderSSLServerAuthenticationEventArgs e) =>
        e.Accept = true; // Blindly accept certificate
}