using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using Serilog;

namespace IntelSapCommon.Outbound;

public class OutboundPipController<TDb, TSender>
{
    private readonly string _pipName;
    private readonly IDataAccessor<TDb> _dataAccessor;
    private readonly IEmailController _emailController;
    private readonly IPipPayloadController<TDb> _pipPayloadController;
    private readonly PipSenderController<TSender> _pipSenderController;
    private readonly ActivityBoard _activityBoard;

    public OutboundPipController
    (
        string pipName,
        IDataAccessor<TDb> dataAccessor,
        IEmailController emailController,
        IPipPayloadController<TDb> pipPayloadController,
        PipSenderController<TSender> pipSenderController,
        ActivityBoard activityBoard
    )
    {
        _pipName = pipName;
        _dataAccessor = dataAccessor;
        _emailController = emailController;
        _pipPayloadController = pipPayloadController;
        _pipSenderController = pipSenderController;
        _activityBoard = activityBoard;
    }

    public string ProcessPayload()
    {
        _activityBoard.LogLaunchStatus("Server beginning to process request.");
        Log.Information($"Starting process for {_pipName}.");
        try
        {
            var snapshot = _dataAccessor.FetchData();
            var payload = _pipPayloadController.CreatePayloadFromSnapshot(snapshot);
            var reply = _pipSenderController.SendPayload(payload);
            var handled = _pipSenderController.HandleReply(reply);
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