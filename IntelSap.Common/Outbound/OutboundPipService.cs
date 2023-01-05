using ChemStarEmailHelper;
using IntelSap.Common.Outbound.Sender;
using Serilog;
using System.Text.Json;
using ChemStarDatabaseHelper.Database;

namespace IntelSap.Common.Outbound;

public class OutboundPipService<TDb>
{
    private readonly string _pipName;
    private readonly IDataAccessor<TDb> _dataAccessor;
    private readonly IEmailController _emailer;
    private readonly ISnapshotConverter<TDb> _snapshotConverter;
    private readonly IPipSender _sender;
    private readonly IDbController _activityBoard;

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
        IDbController activityBoard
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
            Log.Debug(JsonSerializer.Serialize(payload));

            _sender.Send(payload);
            _activityBoard.LogPayloadSent(payload);
            _activityBoard.LogCompletedStatus("Server completed processing request.");
            return payload;
        }
        catch (Exception e)
        {
            _activityBoard.LogFailedStatus(e.Message);
            Log.Error(e, e.Message);
            _emailer.TrySendExceptionEmail(e, e.Message);
            return e.Message;
        }
    }
}