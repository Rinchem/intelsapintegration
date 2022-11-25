namespace IntelSap.Common.Outbound.Sender;

public interface IPipSender
{
    /// <summary>
    /// Sends a pip with the given service content as a payload.
    /// </summary>
    /// <param name="serviceContent">Data to populate the pip to be sent.</param>
    void Send(string serviceContent);
}