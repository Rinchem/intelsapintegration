using System.Xml;
using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSapIntegration.RnifReceiver.Rnif;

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
            SetPipType();
            rnifSender = RnifSenderBuilder.Build(_rnifReceiver);
        }
        catch (Exception e)
        {
            const string msg = "Failed to process Rnif message successfully.";
            Log.Error(e, msg);
            _emailController.SendTechnicalSupportEmail(msg);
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
            _emailController.SendTechnicalSupportEmail(ex.StackTrace ?? ex.Message);
        }
        catch (Exception e)
        {
            const string msg = "Failed to Post Rnif message to PIP api.";
            Log.Error(e, msg);
            _emailController.SendTechnicalSupportEmail(msg);
        }
    }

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
    /// Parse in the request to identify PIP-type.
    /// </summary>
    private void ParseInMessage()
    {
        _rnifReceiver.ReadRequest();
        _rnifReceiver.ParseHeaders();

        // Set to your trading partner's signing certificate to verify signatures
        // on incoming RosettaNet messages when calling ParseRequest.
        _rnifReceiver.SignerCert = new Certificate(Configuration.TradingPartnersSigningCert);

        _rnifReceiver.ParseRequest();
        Log.Debug("Received Service Content: " + _rnifReceiver.ServiceContent);
    }
}