using ChemStarEmailHelper;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSapIntegration.RnifReceiver.Rnif;

public class ReceiverServer
{
    private readonly IEmailController _emailController;
    private readonly Rnifreceiver _rnifReceiver;

    public ReceiverServer(HttpContext httpContext, IEmailController emailController)
    {
        _emailController = emailController;
        _rnifReceiver = new Rnifreceiver(httpContext);
    }

    public void ProcessMessage()
    {
        Log.Debug("Processing message.");

        // Build RnifSender that will be populated with the receiver once validated.
        var rnifSender = new Rnifsender();
        try 
        {
            ParseInMessage();
            rnifSender = RnifSenderBuilder.Build(_rnifReceiver);
        }
        catch (Exception e) {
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
        catch (Exception e)
        {
            const string msg = "Failed to Post Rnif message to PIP api.";
            Log.Error(e, msg);
            _emailController.SendTechnicalSupportEmail(msg);
        }
    }
    
    /// <summary>
    /// Posts message to appropriate endpoint based on PIP-type.
    /// </summary>
    private static void SendMessage(Rnifsender rnifSender)
    {
        Log.Debug("Routing to PIP api based on StandardName: " + rnifSender.StandardName);
        if (rnifSender.StandardName.Contains("3B12R")) {
            rnifSender.URL = Configuration.EndpointTo3B12R;
        }
        else if (rnifSender.StandardName.Contains("3A13")) {
            rnifSender.URL = Configuration.EndpointTo3A13;
        }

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