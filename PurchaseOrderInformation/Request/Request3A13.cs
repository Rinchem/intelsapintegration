using ChemStarCommon.Exceptions;
using IntelSapCommon.Inbound;
using nsoftware.IPWorksEDI;
using Serilog;

namespace PurchaseOrderInformation.Request;

public class Request3A13 : IRequest
{
    private readonly Rnifreceiver _receiver;

    private Rnifsender _sender = new();

    public Request3A13(Rnifreceiver receiver) => _receiver = receiver;

    public string Parse()
    {
        Log.Debug("Parsing request content from HttpContext.");
        try
        {
            _receiver.ReadRequest();
            _receiver.ParseHeaders();
            _receiver.ParseRequest();
            return _receiver.ServiceContent;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to parse request from HttpContext.", e);
        }
    }

    public string BuildResponse()
    {
        Log.Debug("Building response message.");
        const string serviceContent = "<ReceiptAcknowledgement/>";
        const string actionCode = "Acknowledgement.";
        try
        {
            switch (_receiver.ResponseType)
            {
                case RnifreceiverResponseTypes.rtAsync:
                {
                    _sender = new Rnifsender
                    {
                        ReplyMessage = true,
                        ServiceContent = serviceContent,
                        ActionCode = actionCode,
                        URL = Configuration.RnifEndpoint,
                        SignerCert = new Certificate(
                            CertStoreTypes.cstPFXFile,
                            Configuration.SigningCertificate,
                            Configuration.PrivateKeyPassword,
                            "*")
                    };
                    _sender.OnSSLServerAuthentication += AcceptCertificate;
                    return _sender.ServiceContent;
                }
                case RnifreceiverResponseTypes.rtSync:
                {
                    var messageSenderId = _receiver.MessageSenderId;

                    _receiver.Reset();
                    _receiver.ServiceContent = serviceContent;
                    _receiver.ActionCode = actionCode;
                    _receiver.MessageSenderId = messageSenderId;

                    return _receiver.ServiceContent;
                }
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to build response.", e);
        }
    }

    public string SendResponse()
    {
        Log.Debug("Sending response.");
        try
        {
            switch (_receiver.ResponseType)
            {
                case RnifreceiverResponseTypes.rtAsync:
                    _sender.Post();
                    return _sender.ServiceContent;
                case RnifreceiverResponseTypes.rtSync:
                    _receiver.SendResponse();
                    return _receiver.ServiceContent;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to send response.", e);
        }
    }

    private static void AcceptCertificate(object o, RnifsenderSSLServerAuthenticationEventArgs e) =>
        e.Accept = true; // Blindly accept certificate
}