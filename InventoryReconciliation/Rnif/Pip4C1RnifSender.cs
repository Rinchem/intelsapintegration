using ChemStarCommon.Exceptions;
using nsoftware.IPWorksEDI;

namespace InventoryReconciliation.Rnif;

internal class Pip4C1RnifSender : IPipSender<Rnifsender>
{
    private Rnifsender _sender = new();

    public string Send()
    {
        try
        {
            _sender.Post();
            return _sender.ReplyData;
        }
        catch (ChemStarDataException e)
        {
            throw new Exception("RNIF post request failed for Pip4C1.", e);
        }
    }

    public Rnifsender Build(string content)
    {
        _sender = new Rnifsender();
        _sender = BuildHeader(_sender);
        _sender = SetContent(_sender, content);
        _sender = SetSslServerAuthentication(_sender);
        _sender = SetCertificateHandling(_sender);
        _sender = SetEndpoint(_sender);
        return _sender;
    }

    private static Rnifsender BuildHeader(Rnifsender sender)
    {
        // Preamble Header
        sender.StandardName = "RosettaNet.4C1";
        sender.StandardVersion = "V02.03.00";

        // Delivery Header
        sender.SecureTransportRequired = false;
        sender.MessageDateTime = DateTime.Now.ToString("yyyyMMddThhmmss.sssZ");
        sender.MessageReceiverId = "012345678"; // TODO: Find actual MessageReceiverId
        sender.MessageSenderId = "012345678"; // TODO: Find actual MessageSenderId
        sender.MessageTrackingId = sender.MessageSenderId + "_" + sender.MessageDateTime; // TODO: Find actual MessageTrackingId

        // Service Header
        sender.ActionMessage = false;
        sender.SignalMessage = false;
        sender.ReplyMessage = false;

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
        sender.SignerCert = new Certificate(CertStoreTypes.cstPFXFile,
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