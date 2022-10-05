using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSapIntegration.RnifReceiver.Rnif;

/// <summary>
///  Handles building of a RnifSender object based on the incoming RnifReceiver information
/// in order to send to the appropriate PIP api.
/// </summary>
public class RnifSenderBuilder
{
    /// <summary>
    /// Copies the incoming receiving message and turns it into a RnifSender.
    /// </summary>
    /// <returns></returns>
    public static Rnifsender Build(Rnifreceiver rnifReceiver)
    {
        Log.Debug("Copying receiver info over to build RnifSender.");
        Rnifsender rnifSender = new();

        rnifSender.OnSSLServerAuthentication += BlindlyAcceptCertificate;

        rnifSender.ResponseType = RnifsenderResponseTypes.rtAsync;

        // Preamble Header
        // - Contains StandardName + StandardVersion
        rnifSender.StandardName = rnifReceiver.StandardName;
        rnifSender.StandardVersion = rnifReceiver.StandardVersion;

        // Delivery Header
        // - Specify SecureTransportRequired, MessageDateTime, MessageReceiverId, MessageSenderId, and MessageTrackingId properties
        rnifSender.SecureTransportRequired = false;
        rnifSender.MessageDateTime = DateTime.Now.ToString("yyyyMMddThhmmss.sssZ");
        rnifSender.MessageReceiverId = rnifReceiver.MessageReceiverId;
        rnifSender.MessageSenderId = rnifReceiver.MessageSenderId;
        rnifSender.MessageTrackingId = rnifReceiver.MessageTrackingId;

        // Service Header
        // - Properties relevant to the Action, Reply, or Signal
        rnifSender.ActionMessage = true;
        rnifSender.SignalMessage = false;
        rnifSender.ReplyMessage = false;

        rnifSender.MessageSenderId = rnifReceiver.MessageSenderId;
        rnifSender.ServiceContent = rnifReceiver.ServiceContent;

        return rnifSender;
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