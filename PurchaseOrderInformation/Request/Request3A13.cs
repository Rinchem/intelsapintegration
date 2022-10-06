using ChemStarCommon.Exceptions;
using IntelSapCommon.Inbound;
using nsoftware.IPWorksEDI;

namespace PurchaseOrderInformation.Request;

public class Request3A13 : IRequest
{
    private readonly Rnifreceiver _receiver;

    public Request3A13(Rnifreceiver receiver) => _receiver = receiver;

    public string Parse()
    {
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
        try
        {
            var messageSenderId = _receiver.MessageSenderId;

            _receiver.Reset();
            _receiver.ServiceContent = "<ReceiptAcknowledgement/>";
            _receiver.ActionCode = "Acknowledgement.";
            _receiver.MessageSenderId = messageSenderId;

            return _receiver.ServiceContent;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to build response.", e);
        }
    }

    public string SendResponse()
    {
        try
        {
            _receiver.SendResponse();
            return _receiver.ServiceContent;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to send response.", e);
        }
    }
}