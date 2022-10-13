namespace IntelSap.Common.Outbound.Sender;

public interface IPipSender
{
    void Send(string serviceContent);
}