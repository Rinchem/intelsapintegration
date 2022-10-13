using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using Serilog;

namespace IntelSap.Common.Inbound;

public class InboundPipService<T>
{
    private readonly string _pipName;
    private readonly IEmailController _emailController;
    private readonly ActivityBoard _activityBoard;
    private readonly RequestService _requestService;
    private readonly IPayloadConverter<T> _payloadConverter;
    private readonly IPayloadProcessor<T> _payloadProcessor;

    public InboundPipService
    (
        string pipName,
        IEmailController emailController,
        ActivityBoard activityBoard,
        RequestService requestService,
        IPayloadConverter<T> payloadConverter,
        IPayloadProcessor<T> payloadProcessor
    )
    {
        _pipName = pipName;
        _emailController = emailController;
        _activityBoard = activityBoard;
        _requestService = requestService;
        _payloadConverter = payloadConverter;
        _payloadProcessor = payloadProcessor;
    }

    public string ProcessRequest()
    {
        _activityBoard.LogLaunchStatus("Server beginning to process request.");
        Log.Information($"Starting process for {_pipName}.");
        try
        {
            var requestContents = _requestService.GetRequestContents();
            _activityBoard.LogPayloadReceived(requestContents);
            var payload = _payloadConverter.ConvertToPayload(requestContents);
            _payloadProcessor.ProcessPayload(payload);
            //var responseContents = _requestService.SendResponse();
            _activityBoard.LogCompletedStatus("Server completed processing request.");
            return "EndOfProgram";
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