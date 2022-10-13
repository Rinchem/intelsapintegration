using ChemStarCommon.Exceptions;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.ShippingOrderRequest.Request;

public class Request3B12RResponder
{
    public static void SendAsyncResponse(Rnifreceiver rnifReceiver)
    {
        try
        {
            Log.Debug($"Building rnif async response. Target endpoint: {Configuration.CustomerEndpoint}");

            Rnifsender rnifsender = new();
            rnifsender.ReplyMessage = true;
            rnifsender.ServiceContent = "<ReceiptAcknowledgement/>";
            rnifsender.ActionCode = "Acknowledgement.";
            rnifsender.URL = Configuration.CustomerEndpoint;
            rnifsender.ResponseType = RnifsenderResponseTypes.rtAsync;

            // Build header for Acknowledgement from header info of receiver.
            // rnifsender.MessageSenderId = rnifReceiver.MessageReceiverId;
            // rnifsender.MessageTrackingId = rnifReceiver.MessageTrackingId;

            // Sign the data.
            rnifsender.SignerCert = new Certificate(CertStoreTypes.cstPFXFile,
                Configuration.RinchemCertificateWithKey,
                Configuration.PrivateKeyPassword,
                "*");

            rnifsender.OnSSLServerAuthentication += BlindlyAcceptCertificate;
            Log.Debug("Sending Ack response.");
            rnifsender.Post();
            Log.Debug("Response sent.");
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to send async response.", e);
        }
    }

    /// <summary>
    /// Temporary method used to accept certificate to get this to work. Work around certificate
    /// handling will be done in future.
    /// </summary>
    private static void BlindlyAcceptCertificate(object o, RnifsenderSSLServerAuthenticationEventArgs e)
    {
        e.Accept = true;
    }
}