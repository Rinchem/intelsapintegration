namespace IntelSap.Common.Outbound;

public class SenderService<T>
{
    private readonly ISender<T> _sender;

    public SenderService(ISender<T> sender) => _sender = sender;

    public string Send(string message)
    {
        try
        {
            _sender.Build(message);
            return _sender.Send();
        }
        catch (Exception e)
        {
            throw new Exception(e.Message, e);
        }
    }

    public string HandleReply(string reply)
    {
        // TODO: Write logic to handle replies from sent messages
        return reply;
    }
}