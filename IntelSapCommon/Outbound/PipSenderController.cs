using Serilog;

namespace IntelSapCommon.Outbound;

public class PipSenderController<T>
{
    private readonly IPipSender<T> _sender;

    public PipSenderController(IPipSender<T> sender) => _sender = sender;

    public string SendPayload(string message)
    {
        try
        {
            Log.Debug("Sending post request.");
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
        Log.Debug("Handling reply.");
        // TODO: Write logic to handle replies from sent messages
        return reply;
    }
}