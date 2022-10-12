using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using Serilog;

namespace IntelSap.Common.Outbound;

public class OutboundPipService<TDb, TSender>
{
    private readonly string _pipName;
    private readonly IDataAccessor<TDb> _dataAccessor;
    private readonly IEmailController _emailController;
    private readonly ISnapshotConverter<TDb> _snapshotConverter;
    private readonly SenderService<TSender> _senderService;
    private readonly ActivityBoard _activityBoard;

    public OutboundPipService
    (
        string pipName,
        IDataAccessor<TDb> dataAccessor,
        IEmailController emailController,
        ISnapshotConverter<TDb> snapshotConverter,
        SenderService<TSender> senderService,
        ActivityBoard activityBoard
    )
    {
        _pipName = pipName;
        _dataAccessor = dataAccessor;
        _emailController = emailController;
        _snapshotConverter = snapshotConverter;
        _senderService = senderService;
        _activityBoard = activityBoard;
    }

    public string ProcessPayload()
    {
        _activityBoard.LogLaunchStatus("Server beginning to process request.");
        Log.Information($"Starting process for {_pipName}.");
        try
        {
            var snapshot = _dataAccessor.FetchData();
            var payload = _snapshotConverter.ConvertToPayload(snapshot);
            var reply = _senderService.Send(payload);
            var handled = _senderService.HandleReply(reply);
            _activityBoard.LogPayloadSent(payload);
            _activityBoard.LogCompletedStatus("Server completed processing request.");
            return handled;
        }
        catch (ChemStarTechnicalException e)
        {
            return ProcessException(e, e.Message,
                m => _emailController.TrySendTechnicalSupportEmail(m));
        }
        catch (ChemStarDataException e)
        {
            return ProcessException(e, e.Message,
                m => _emailController.TrySendDataSupportEmail(m));
        }
        catch (ChemStarException e)
        {
            return ProcessException(e, e.Message,
                m => _emailController.TrySendExceptionEmail(e, m));
        }
        catch (Exception e)
        {
            return ProcessException(e, "Unhandled exception encountered.",
                m => _emailController.TrySendExceptionEmail(e, m));
        }
    }

    private string ProcessException(Exception e, string message, Func<string, bool> trySendEmail)
    {
        _activityBoard.LogFailedStatus(message);
        Log.Error(e, message);
        trySendEmail(message);
        return e.Message;
    }
}