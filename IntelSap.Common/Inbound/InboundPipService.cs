using ChemStarEmailHelper;
using Serilog;

namespace IntelSap.Common.Inbound;

public class InboundPipService<T>
{
    private readonly InboundPipServiceOptions _pipOptions;
    private readonly IEmailController _emailController;
    private readonly ActivityBoard _activityBoard;
    private readonly IPayloadConverter<T> _payloadConverter;
    private readonly IPayloadProcessor<T> _payloadProcessor;

    public InboundPipService
    (
        InboundPipServiceOptions pipOptions,
        IEmailController emailController,
        ActivityBoard activityBoard,
        IPayloadConverter<T> payloadConverter,
        IPayloadProcessor<T> payloadProcessor
    )
    {
        _pipOptions = pipOptions;
        _emailController = emailController;
        _activityBoard = activityBoard;
        _payloadConverter = payloadConverter;
        _payloadProcessor = payloadProcessor;
    }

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
            var message = "Failed to process request.";
            Log.Error(e, message);
            _activityBoard.LogFailedStatus(message);
            _emailController.TrySendExceptionEmail(e, message);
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