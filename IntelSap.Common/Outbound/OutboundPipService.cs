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
    private readonly IEmailController _emailer;
    private readonly ISnapshotConverter<TDb> _snapshotConverter;
    private readonly IPipSender _sender;
    private readonly ActivityBoard _activityBoard;

    /// <param name="pipName">name of pip used in logging.</param>
    /// <param name="dataAccessor">to fetch the data that will populate the pip.</param>
    /// <param name="emailer">to sends emails.</param>
    /// <param name="snapshotConverter">to convert the fetched data to the pip payload.</param>
    /// <param name="sender">to send the pip payload.</param>
    /// <param name="activityBoard">used for logging to a database.</param>
    public OutboundPipService
    (
        string pipName,
        IDataAccessor<TDb> dataAccessor,
        IEmailController emailer,
        ISnapshotConverter<TDb> snapshotConverter,
        IPipSender sender,
        ActivityBoard activityBoard
    )
    {
        _pipName = pipName;
        _dataAccessor = dataAccessor;
        _emailer = emailer;
        _snapshotConverter = snapshotConverter;
        _sender = sender;
        _activityBoard = activityBoard;
    }

    /// <summary>
    /// Sends a pip containing a payload with data retrieved and converted to the pip format.
    /// </summary>
    /// <returns>The payload sent in string format.</returns>
    public string ProcessPayload()
    {
        _activityBoard.LogLaunchStatus("Server beginning to process request.");
        Log.Information($"Starting process for {_pipName}.");
        try
        {
            var snapshot = _dataAccessor.FetchData();
            var payload = _snapshotConverter.ConvertToPayload(snapshot);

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
                message => _emailer.TrySendTechnicalSupportEmail(message));
        }
        catch (ChemStarDataException e)
        {
            return ProcessException(e, e.Message,
                message => _emailer.TrySendDataSupportEmail(message));
        }
        catch (ChemStarException e)
        {
            return ProcessException(e, e.Message,
                message => _emailer.TrySendExceptionEmail(e, message));
        }
        catch (Exception e)
        {
            return ProcessException(e, "Unhandled exception encountered.",
                message => _emailer.TrySendExceptionEmail(e, message));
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