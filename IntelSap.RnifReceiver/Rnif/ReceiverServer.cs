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
            if (IsMessageAcknowledgement()) 
                return;

            TryHandleResponse();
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

    /// <summary>
    /// If a timeout occurs during Acknowledgement Post, the payload should continue to be sent to our API
    ///  programs to continue processing.
    /// </summary>
    private void TryHandleResponse()
    {
        try
        {
            HandleResponse();
        }
        catch (Exception ex)
        {
            const string msg = "Warning: Rnif handler timed out during Acknowledgement Post().\n" +
                "Generating email alert and moving on to routing to associated PIP endpoint.";
            Log.Warning(ex, msg);
            _emailController.SendExceptionEmail(ex, msg);
        }
    }

    private bool IsMessageAcknowledgement()
    {
        if (!_rnifReceiver.SignalCode.Contains("Acknowledgment")) 
            return false;

        Log.Debug("Acknowledgment received.");
        return true;

    }

    /// <summary>
    /// Send response either synchronously or asynchronously back to Intel to acknowledge that we received their file.
    /// </summary>
    private void HandleResponse()
    {
        // Override flag to skip sending Acknowledgment.
        if (Configuration.SkipAckStep)
        {
            Log.Debug($"Skipping Ack Step because SkipStep set to: {Configuration.SkipAckStep}");
            return;
        }

        Log.Debug("Response Type: " + _rnifReceiver.ResponseType);
        const string serviceContent = "<ReceiptAcknowledgment/>";
        const string signalCode = "Receipt Acknowledgment";

        switch (_rnifReceiver.ResponseType)
        {
            case RnifreceiverResponseTypes.rtAsync:
            {
                var now = DateTime.Now.ToString("yyyyMMddThhmmss.sssZ");
                var rnifSender = new Rnifsender
                {
                    // preamble header
                    StandardName = _rnifReceiver.StandardName,
                    StandardVersion = _rnifReceiver.StandardVersion, 
                    // delivery header
                    SecureTransportRequired = _rnifReceiver.SecureTransportRequired,
                    MessageDateTime = _rnifReceiver.MessageDateTime, //TODO need our own timestamp but .sssZ needs forceful printing.
                    MessageReceiverId = _rnifReceiver.MessageSenderId,
                    MessageSenderId = _rnifReceiver.MessageReceiverId,
                    MessageTrackingId = _rnifReceiver.MessageTrackingId + now,
                    // service header
                    // ActionMessage = false,
                    SignalMessage = true,
                    ReplyMessage = true,
                    BusinessActivity = _rnifReceiver.BusinessActivity,
                    FromRole = _rnifReceiver.ToRole,
                    FromService = _rnifReceiver.ToService,
                    ActionCode = _rnifReceiver.ActionCode,
                    ToRole = _rnifReceiver.FromRole,
                    ToService = _rnifReceiver.FromService,
                    ResponseType = RnifsenderResponseTypes.rtAsync,
                    PIPCode = _rnifReceiver.PIPCode,
                    PIPInstanceId = _rnifReceiver.PIPInstanceId + "1", // TODO? needs to be unique running but maybe not for ack?
                    PIPVersion = _rnifReceiver.PIPVersion,
                    PartnerKnown = true,
                    PartnerId = "002208627",
                    SignalCode = signalCode,
                    SignalVersion = "V02.00",
                    // Testing these 2 below.
                    OriginalActionCode = _rnifReceiver.ActionCode,
                    OriginalMessageTrackingId = _rnifReceiver.MessageTrackingId,
                    // Sign the data.
                    SignerCert = new Certificate(
                        CertStoreTypes.cstPFXFile,
                        Configuration.RinchemCertificateWithKey,
                        Configuration.PrivateKeyPassword,
                        "*"),
                    // Assign customer endpoint.
                    URL = Configuration.CustomerEndpoint,
                    ServiceContent = serviceContent
                };

                Log.Debug($"Sending Async Ack to: {Configuration.CustomerEndpoint}");

                rnifSender.OnSSLServerAuthentication += AcceptCertificate;
                rnifSender.Post();

                Log.Debug("RequestHeaders: \n" + rnifSender.Config("RequestHeaders") + "\n");
                Log.Debug("RequestBody: \n" + rnifSender.Config("RequestBody") + "\n");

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

                Log.Debug("RequestHeaders: \n" + _rnifReceiver.Config("RequestHeaders") + "\n");
                Log.Debug("RequestBody: \n" + _rnifReceiver.Config("RequestBody") + "\n");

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