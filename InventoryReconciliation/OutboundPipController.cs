using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using InventoryReconciliation.DataAccessor;
using InventoryReconciliation.IPip;
using InventoryReconciliation.Rnif;
using Serilog;

namespace InventoryReconciliation;

public class OutboundPipController<TDb, TSender>
{
    private readonly string _pipName;
    private readonly IDataAccessor<TDb> _dbAccessor;
    private readonly IEmailController _emailController;
    private readonly IPipPayloadController<TDb> _pipPayloadController;
    private readonly PipSenderController<TSender> _pipSenderController;
    private readonly ActivityBoard _activityBoard;

    public OutboundPipController
    (
        string pipName,
        IDataAccessor<TDb> dbAccessor,
        IEmailController emailController,
        IPipPayloadController<TDb> pipPayloadController,
        PipSenderController<TSender> pipSenderController,
        ActivityBoard activityBoard
    )
    {
        _pipName = pipName;
        _dbAccessor = dbAccessor;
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
            var snapshot = _dbAccessor.FetchData();
            var payload = _pipPayloadController.CreatePayloadFromSnapshot(snapshot);
            var reply = _pipSenderController.SendPayload(payload);
            var handled = _pipSenderController.HandleReply(reply);
            _activityBoard.LogPayloadSent(payload);
            _activityBoard.LogCompletedStatus("Server completed processing request.");
            return handled;
        }
        catch (ChemStarTechnicalException e)
        {
            _activityBoard.LogFailedStatus(e.Message);
            Log.Error(e, e.Message);
            _emailController.TrySendTechnicalSupportEmail(e.Message);
            return e.Message;
        }
        catch (ChemStarDataException e)
        {
            _activityBoard.LogFailedStatus(e.Message);
            Log.Error(e, e.Message);
            _emailController.TrySendDataSupportEmail(e.Message);
            return e.Message;
        }
        catch (ChemStarException e)
        {
            _activityBoard.LogFailedStatus(e.Message);
            Log.Error(e, e.Message);
            _emailController.TrySendExceptionEmail(e, e.Message);
            return e.Message;
        }
        catch (Exception e)
        {
            const string errorMessage = "Unhandled exception encountered.";
            _activityBoard.LogFailedStatus(errorMessage);
            Log.Error(e, errorMessage);
            _emailController.TrySendExceptionEmail(e, errorMessage);
            return e.Message;
        }
    }
}