using IntelSap.WasteUpdate._4C1.Models;
using nsoftware.IPWorksEDI;
using Serilog;

namespace _3B12R.TestSender._4C1Scrap;

/// <summary>
/// Class used to handle interactions between the RNIFSender object within the
/// RosettaNet library. It essentially takes in a list of 4C1 PIP objects, configures
/// the sender and sends them out to the awaiting party(i.e. customer).
/// </summary>
public class Rnif4C1ScrapSenderController
{
    private readonly Rnifsender _rnifSender;
    private readonly List<WasteUpdate> _wasteUpdates;

    public Rnif4C1ScrapSenderController(List<WasteUpdate> wasteUpdates)
    {
        _rnifSender = new Rnifsender();
        _wasteUpdates = wasteUpdates;
    }

    public void SendOutNotifications()
    {
        // Configure RnifSender headers.
        Log.Debug("Configuring headers..");
        ConfigureHeaders();

        // Send each Pip.4C1Scrap.
        foreach (var order in _wasteUpdates)
        {
            // Attach 4C1Scrap payload.
            var wasteUpdate = Pip4C1PayloadConverter.ConvertPipToString(order);
            _rnifSender.ServiceContent = wasteUpdate;

            SendMessage();

            // Handle response.
            // Log.Debug("Grabbing response: \n");
            // Log.Debug(_rnifSender.ReplyData);
        }
    }

    // Build sender headers.
    private void ConfigureHeaders()
    {
        // Set message type.
        _rnifSender.ResponseType = RnifsenderResponseTypes.rtAsync;

        // Preamble Header
        // - Contains StandardName + StandardVersion
        _rnifSender.StandardName = "RosettaNet.4C1Scrap";
        _rnifSender.StandardVersion = "V20.0.8162";

        // Delivery Header
        // - Specify SecureTransportRequired, MessageDateTime, MessageReceiverId, MessageSenderId, and MessageTrackingId properties
        _rnifSender.SecureTransportRequired = false;
        _rnifSender.MessageDateTime = DateTime.Now.ToString("yyyyMMddThhmmss.sssZ");
        _rnifSender.MessageReceiverId = "012345678";
        _rnifSender.MessageSenderId = "012345678";
        _rnifSender.MessageTrackingId = _rnifSender.MessageDateTime;

        // Service Header
        // - Properties relevant to the Action, Reply, or Signal
        _rnifSender.ActionMessage = true;
        _rnifSender.SignalMessage = false;
        _rnifSender.ReplyMessage = false;
    }

    /// <summary>
    /// Once the headers of the RnifSender are configured to the destination,
    /// this method is called to initiate the transfer.
    /// </summary>
    private void SendMessage()
    {
        _rnifSender.OnSSLServerAuthentication += BlindlyAcceptCertificate;

        // Sign the data with our private key.
        _rnifSender.SignerCert = new Certificate(CertStoreTypes.cstPFXFile,
            Configuration.SigningCertificate,
            Configuration.PrivateKeyPassword,
            "*");

        // Assign to customer endpoint.
        _rnifSender.URL = Configuration.ReceivingPipEndpoint;

        try
        {
            Log.Debug("Posting to CustomerURL: " + Configuration.ReceivingPipEndpoint);
            _rnifSender.Post();
        }
        catch (Exception e)
        {
            Log.Error(e, "Failed to post.");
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