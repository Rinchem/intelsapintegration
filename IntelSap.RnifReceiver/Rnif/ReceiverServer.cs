using System.Xml;
using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using IntelSap.Common;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.RnifReceiver.Rnif;

public class ReceiverServer
{
    private readonly IEmailController _emailController;
    private readonly Rnifreceiver _rnifReceiver;
    private string _pipType = "";

    public ReceiverServer(HttpContext httpContext, IEmailController emailController)
    {
        _emailController = emailController;
        _rnifReceiver = new Rnifreceiver(httpContext);
    }

    public void ProcessMessage()
    {
        Log.Debug("Processing message.");

        // Build RnifSender that will be populated with the receiver once validated.
        Rnifsender? rnifSender;
        try
        {
            ParseInMessage();
            HandleResponse();
            SetPipType();
            rnifSender = SenderBuilder.Build(_rnifReceiver);
        }
        catch (Exception e)
        {
            const string msg = "Failed to process Rnif message successfully.";
            Log.Error(e, msg);
            _emailController.SendExceptionEmail(e, e.Message);
            return;
        }

        // Send request over to PIP-specific api.
        try
        {
            SendMessage(rnifSender);
        }
        catch (ChemStarTechnicalException ex)
        {
            Log.Error(ex, ex.StackTrace ?? ex.Message);
            _emailController.SendExceptionEmail(ex, ex.StackTrace ?? ex.Message);
        }
        catch (Exception e)
        {
            const string msg = "Failed to Post Rnif message to PIP api.";
            Log.Error(e, msg);
            _emailController.SendExceptionEmail(e, msg + "\n" + e.StackTrace);
        }
    }

    private void HandleResponse()
    {
        // Override flag to skip sending Acknowledgment.
        if (Configuration.SkipAckStep)
        {
            Log.Debug($"Skipping Ack Step because SkipStep set to: {Configuration.SkipAckStep}");
            return;
        }

        Log.Debug("Response Type: " + _rnifReceiver.ResponseType);
        const string serviceContent = "<ReceiptAcknowledgement/>";
        const string signalCode = "Acknowledgement.";

        switch (_rnifReceiver.ResponseType)
        {
            case RnifreceiverResponseTypes.rtAsync:
            {
                var rnifSender = new Rnifsender
                {
                    // preamble header
                    StandardName = _rnifReceiver.StandardName,
                    StandardVersion = _rnifReceiver.StandardVersion, 
                    // delivery header
                    SecureTransportRequired = Configuration.SecureTransport,
                    MessageDateTime = DateTime.Now.ToString("yyyyMMddThhmmss.sssZ"),
                    MessageReceiverId = _rnifReceiver.MessageReceiverId,
                    MessageSenderId = _rnifReceiver.MessageSenderId,
                    MessageTrackingId = _rnifReceiver.MessageTrackingId,
                    // service header
                    ReplyMessage = true,
                    SignalMessage = true,
                    SignalCode = signalCode,
                    ServiceContent = serviceContent,
                    URL = Configuration.CustomerEndpoint,
                    SignerCert = new Certificate(
                        CertStoreTypes.cstPFXFile,
                        Configuration.RinchemCertificateWithKey,
                        Configuration.PrivateKeyPassword,
                        "*")
                };

                Log.Debug($"Sending Async Ack to: {Configuration.CustomerEndpoint}");
                Log.Debug(CommonMethods.LogEntireSenderPayload(rnifSender));
                rnifSender.OnSSLServerAuthentication += AcceptCertificate;
                rnifSender.Post();

                break;
            }
            case RnifreceiverResponseTypes.rtSync:
            {
                var standardName = _rnifReceiver.StandardName;
                var standardVersion = _rnifReceiver.StandardVersion;

                var secureTransportRequired = _rnifReceiver.SecureTransportRequired;
                var messageDateTime = DateTime.Now.ToString("yyyyMMddThhmmss.sssZ");
                var messageReceiverId = _rnifReceiver.MessageReceiverId;
                var messageSenderId = _rnifReceiver.MessageSenderId;
                var messageTrackingId = _rnifReceiver.MessageTrackingId;

                _rnifReceiver.Reset();
                // preamble header
                _rnifReceiver.StandardName = standardName;
                _rnifReceiver.StandardVersion = standardVersion;
                // delivery header
                _rnifReceiver.SecureTransportRequired = secureTransportRequired;
                _rnifReceiver.MessageDateTime = messageDateTime;
                _rnifReceiver.MessageReceiverId = messageReceiverId;
                _rnifReceiver.MessageSenderId = messageSenderId;
                _rnifReceiver.MessageTrackingId = messageTrackingId;
                // service header
                _rnifReceiver.ReplyMessage = true;
                _rnifReceiver.SignalMessage = true;
                _rnifReceiver.SignalCode = signalCode;
                _rnifReceiver.ServiceContent = serviceContent;
                _rnifReceiver.PartnerURL = Configuration.CustomerEndpoint;
                _rnifReceiver.SignerCert = new Certificate(
                    CertStoreTypes.cstPFXFile,
                    Configuration.RinchemCertificateWithKey,
                    Configuration.PrivateKeyPassword,
                    "*");

                Log.Debug($"Sending Sync Ack to: {Configuration.CustomerEndpoint}");

                _rnifReceiver.SendResponse();

                break;
            }
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private static void AcceptCertificate(object o, RnifsenderSSLServerAuthenticationEventArgs e) => 
        e.Accept = true; // Blindly accept certificate

    // Convert service content to XML to identify PIP type from root element.
    private void SetPipType()
    {
        var xdoc = new XmlDocument();
        xdoc.LoadXml(_rnifReceiver.ServiceContent);
        _pipType = xdoc.DocumentElement.Name;
        Log.Debug("Root Name: " + _pipType);
    }

    /// <summary>
    /// Posts message to appropriate endpoint based on PIP-type.
    /// </summary>
    private void SendMessage(Rnifsender rnifSender)
    {
        Log.Debug("Routing to PIP api based on PipType: " + _pipType);

        if (_pipType == null)
            throw new ChemStarTechnicalException("Piptype is null.");

        if (_pipType.Contains("3B12"))
            rnifSender.URL = Configuration.EndpointTo3B12R;
        else if (_pipType.Contains("3A13"))
            rnifSender.URL = Configuration.EndpointTo3A13;
        else if (_pipType.Contains("4C1"))
            rnifSender.URL = Configuration.EndpointTo4C1;

        rnifSender.Post();
    }

    /// <summary>
    ///     Parse in the request to identify PIP-type.
    /// </summary>
    private void ParseInMessage()
    {
        _rnifReceiver.ReadRequest();
        _rnifReceiver.ParseHeaders();

        // Set to your trading partner's signing certificate to verify signatures
        // on incoming RosettaNet messages when calling ParseRequest.
        _rnifReceiver.SignerCert = new Certificate(Configuration.TradingPartnersSigningCert);

        _rnifReceiver.ParseRequest();
        Log.Debug(CommonMethods.LogEntireReceiverPayload(_rnifReceiver));
    }
}