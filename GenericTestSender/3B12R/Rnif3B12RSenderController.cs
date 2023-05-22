using IntelSap.ShippingOrderRequest._3B12R.Models;
using nsoftware.IPWorksEDI;
using Serilog;

namespace _3B12R.TestSender._3B12R;

/// <summary>
/// Class used to handle interactions between the RNIFSender object within the
/// RosettaNet library. It essentially takes in a list of 3B2 PIP objects, configures
/// the sender and sends them out to the awaiting party(i.e. customer).
/// </summary>
public class Rnif3B12RSenderController
{
    private readonly Rnifsender _rnifSender;
    private readonly List<ShippingOrderRequest> _shippingOrders;

    public Rnif3B12RSenderController(List<ShippingOrderRequest> shippingOrders)
    {
        _rnifSender = new Rnifsender();
        _shippingOrders = shippingOrders;
    }

    public void SendOutNotifications()
    {
        // Configure RnifSender headers.
        Log.Debug("Configuring headers..");
        ConfigureHeaders();

        // Send each Pip.3B12R.
        foreach (var order in _shippingOrders)
        {
            // Attach 3B2 payload.
            var orderRequest = PipConverter.ConvertPipToString(order);
            _rnifSender.ServiceContent = orderRequest;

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
        _rnifSender.StandardName = "RosettaNet.3B12R";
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
        _rnifSender.ActionMessage = false;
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