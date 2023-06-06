using ChemStarDatabaseHelper.Database;
using ChemStarEmailHelper;
using Serilog;

namespace IntelSap.Common.Inbound;

public class InboundPipService<T>
{
    private readonly InboundPipServiceOptions _pipOptions;
    private readonly IEmailController _emailer;
    private readonly IDbController _activityBoard;
    private readonly IPayloadConverter<T> _payloadConverter;
    private readonly IPayloadProcessor<T> _payloadProcessor;

    /// <param name="pipOptions"></param>
    /// <param name="emailer">to sends emails.</param>
    /// <param name="activityBoard">used for logging to a database.</param>
    /// <param name="payloadConverter">to convert request data to a local data structure.</param>
    /// <param name="payloadProcessor">to utilize the request data.</param>
    public InboundPipService
    (
        InboundPipServiceOptions pipOptions,
        IEmailController emailer,
        IDbController activityBoard,
        IPayloadConverter<T> payloadConverter,
        IPayloadProcessor<T> payloadProcessor
    )
    {
        _pipOptions = pipOptions;
        _emailer = emailer;
        _activityBoard = activityBoard;
        _payloadConverter = payloadConverter;
        _payloadProcessor = payloadProcessor;
    }

    /// <summary>
    /// Extracts payload data from a received pip and processes the data
    /// </summary>
    /// <param name="request">an http request in the form of a pip.</param>
    /// <returns>
    /// An error message if the request failed to be processed, otherwise an empty string.
    /// </returns>
    public string ProcessRequest(IRequest request)
    {
        Log.Information($"Starting process for {_pipOptions.PipName}.");
        try
        {
            _activityBoard.LogLaunchStatus("Server beginning to process request.");
            var requestContents = GetRequestContents(request);
            _activityBoard.LogPayloadReceived(requestContents);
            var payload = ConvertContentToPayload(requestContents);
            _payloadProcessor.ProcessPayload(payload);
            _activityBoard.LogCompletedStatus("Server completed processing request.");
            return "";
        }
        catch (Exception e)
        {
            const string message = "Failed to process request.";
            Log.Error(e, message);
            _activityBoard.LogFailedStatus(message);
            _emailer.TrySendExceptionEmail(e, message);
            return e.Message;
        }
    }

    private static string GetRequestContents(IRequest request)
    {
        Log.Information("Getting request content.");
        try
        {
            var requestContents = request.Parse();
            return requestContents;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to get request content.");
            throw;
        }
    }

    private T ConvertContentToPayload(string requestContents)
    {
        try
        {
            var payload = _payloadConverter.ConvertToPayload(requestContents);
            return payload;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to convert content to payload.");
            throw;
        }
    }
}