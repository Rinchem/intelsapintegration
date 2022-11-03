using System.Text;
using ChemStarCommon.Exceptions;
using ChemStarCommon.ExtensionMethods;
using ChemStarEmailHelper;
using IntelSap.Common.Outbound.Sender;
using Serilog;

namespace IntelSap.Common.Outbound;

public class OutboundPipService<TDb, TSender>
{
    private readonly string _pipName;
    private readonly IDataAccessor<TDb> _dataAccessor;
    private readonly IEmailController _emailController;
    private readonly ISnapshotConverter<TDb> _snapshotConverter;
    private readonly IPipSender _sender;
    private readonly ActivityBoard _activityBoard;

    public OutboundPipService
    (
        string pipName,
        IDataAccessor<TDb> dataAccessor,
        IEmailController emailController,
        ISnapshotConverter<TDb> snapshotConverter,
        IPipSender sender,
        ActivityBoard activityBoard
    )
    {
        _pipName = pipName;
        _dataAccessor = dataAccessor;
        _emailController = emailController;
        _snapshotConverter = snapshotConverter;
        _sender = sender;
        _activityBoard = activityBoard;
    }

    public string ProcessPayload(bool serviceContentOverride, string pathToOverridenFile)
    {
        _activityBoard.LogLaunchStatus("Server beginning to process request.");
        Log.Information($"Starting process for {_pipName}.");
        try
        {
            var snapshot = _dataAccessor.FetchData();
            var payload = _snapshotConverter.ConvertToPayload(snapshot);

            // TODO Temp injection for Connection Testing 
            if (serviceContentOverride)
            {
                Log.Debug("Overriding Service Content.");
                payload = File.ReadAllText(pathToOverridenFile, Encoding.UTF8);
            }

            Log.Debug("Sending payload");
            Log.Debug(payload.Serialize());

            _sender.Send(payload);
            _activityBoard.LogPayloadSent(payload);
            _activityBoard.LogCompletedStatus("Server completed processing request.");
            return payload;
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