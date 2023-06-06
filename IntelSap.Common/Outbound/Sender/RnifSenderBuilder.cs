using Microsoft.Extensions.Configuration;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.Common.Outbound.Sender;

public class RnifSenderBuilder
{
    /// <summary>
    ///     In order to send out notifications you must configure the headers
    ///     for the RNIF transfer and attach the PIP as a string to the ServiceContent property.
    /// </summary>
    public static Rnifsender Build(IConfigurationSection _config, string serviceContent)
    {
        Log.Information("Configuring RnifSender to send PIP.");

        var now = DateTime.Now.ToString("yyyyMMddThhmmss.000Z"); // TODO 000 forcing 3 sig digits after decimal
        var rnifSender = new Rnifsender
        {
            // Preamble Header
            StandardName = _config["Headers:Preamble:StandardName"],
            StandardVersion = _config["Headers:Preamble:StandardVersion"],
            // Delivery Header
            SecureTransportRequired = Convert.ToBoolean(_config["Headers:Delivery:SecureTransportRequired"]),
            MessageDateTime = now,
            MessageReceiverId = _config["Headers:Delivery:MessageReceiverId"],
            MessageSenderId = _config["Headers:Delivery:MessageSenderId"],
            MessageTrackingId = _config["Headers:Delivery:MessageTrackingId"] + now,
            // Service Header
            ActionMessage = true,
            SignalMessage = false,
            ReplyMessage = false,
            BusinessActivity = _config["Headers:ServiceHeader:BusinessActivity"],
            FromRole = _config["Headers:ServiceHeader:FromRole"],
            FromService = _config["Headers:ServiceHeader:FromService"],
            ActionCode = _config["Headers:ServiceHeader:ActionCode"],
            ToRole = _config["Headers:ServiceHeader:ToRole"],
            ToService = _config["Headers:ServiceHeader:ToService"],
            PIPCode = _config["Headers:ServiceHeader:PipCode"],
            PIPInstanceId = _config["Headers:ServiceHeader:PipInstanceId"] + "1", //TODO: Need a running number
            PIPVersion = _config["Headers:ServiceHeader:PipVersion"],
            PartnerKnown = true,
            PartnerId = _config["Headers:ServiceHeader:PartnerId"],
            GlobalUsageCode = RnifsenderGlobalUsageCodes.gucTest,
            ResponseType = RnifsenderResponseTypes.rtAsync,
            // Sign the data.
            SignerCert = new Certificate(CertStoreTypes.cstPFXFile,
                _config["IntelConnection:SigningCertificate"],
                _config["IntelConnection:SigningCertificatePassword"],
                "*"),
            // Assign customer endpoint.
            URL = _config["IntelConnection:ApiEndpoint"],
            // Attach 4B2 as payload.
            ServiceContent = serviceContent
        };
        // Log.Debug(CommonMethods.LogEntireSenderPayload(rnifSender));

        rnifSender.OnSSLServerAuthentication += BlindlyAcceptCertificate;
        return rnifSender;
    }

    private static void BlindlyAcceptCertificate(object o, RnifsenderSSLServerAuthenticationEventArgs e) =>
        e.Accept = true;
}