using ChemStarCommon.Exceptions;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSapIntegration.ShippingOrderRequest.RnifReceiver;

public class RnifResponder
{
    public void SendSynchronousResponse(Rnifreceiver rnifReceiver)
    {
        try
        {
            Log.Debug("Building rnif sync response.");

            // Build header for Acknowledgement.
            var messageSenderId = rnifReceiver.MessageSenderId;
            var actionCode = "Acknowledgement.";

            // Reset all header properties to values appropriate for a response.
            rnifReceiver.Reset();
            // rnifReceiver.Attachments.Clear();
            // rnifReceiver.QOSSpecifications.Clear();
            rnifReceiver.ServiceContent = "<ReceiptAcknowledgement/>";
            rnifReceiver.ActionCode = actionCode;
            rnifReceiver.MessageSenderId = messageSenderId;

            rnifReceiver.SendResponse();
            Log.Debug("Response sent.");
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to send synch response.", e);
        }
    }

    public void SendAsynchronousResponse(Rnifreceiver rnifReceiver)
    {
        try
        {
            Log.Debug($"Building rnif async response. Target endpoint: {Configuration.CustomerEndpoint}");

            Rnifsender rnifsender = new();
            rnifsender.ReplyMessage = true;
            rnifsender.ServiceContent = "<ReceiptAcknowledgement/>";
            rnifsender.ActionCode = "Acknowledgement.";

            rnifsender.URL = Configuration.CustomerEndpoint;

            // Sign the data.
            rnifsender.SignerCert = new Certificate(CertStoreTypes.cstPFXFile,
                Configuration.RinchemCertificateWithKey,
                Configuration.PrivateKeyPassword,
                "*");

            rnifsender.OnSSLServerAuthentication += BlindlyAcceptCertificate;

            // Build header for Acknowledgement from header info of receiver.
            // i.e. rnifSender.messageId = rnifreceiver.messageId;

            rnifsender.Post();
            Log.Debug("Response sent.");
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to send asynch response.", e);
        }
    }

    /// <summary>
    /// Temporary method used to accept certificate to get this to work. Work around certificate
    /// handling will be done in future.
    /// </summary>
    private void BlindlyAcceptCertificate(object o, RnifsenderSSLServerAuthenticationEventArgs e)
    {
        e.Accept = true;
    }
}