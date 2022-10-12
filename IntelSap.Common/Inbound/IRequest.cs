namespace IntelSapCommon.Inbound;

public interface IRequest
{
    public string Parse();

    public string BuildResponse();

    public string SendResponse();
}