namespace PurchaseOrderInformation.Request;

public interface IRequest
{
    public string Parse();

    public string BuildResponse();

    public string SendResponse();
}