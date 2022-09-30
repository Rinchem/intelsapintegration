using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using PurchaseOrderInformation.Domain;
using PurchaseOrderInformation.Payload;
using PurchaseOrderInformation.Pip3A13;
using PurchaseOrderInformation.Request;
using Serilog;

namespace PurchaseOrderInformation;

public class InboundPipController<T>
{
    private readonly string _pipName;
    private readonly IEmailController _emailController;
    private readonly ActivityBoard _activityBoard;
    private readonly RequestController _requestController;
    private readonly IPipPayloadConverter<T> _pipPayloadController;
    private readonly IPayloadProcessor<T> _payloadProcessor;

    public InboundPipController
    (
        string pipName,
        IEmailController emailController,
        ActivityBoard activityBoard,
        RequestController requestController,
        IPipPayloadConverter<T> pipPayloadController,
        IPayloadProcessor<T> payloadProcessor
    )
    {
        _pipName = pipName;
        _emailController = emailController;
        _activityBoard = activityBoard;
        _requestController = requestController;
        _pipPayloadController = pipPayloadController;
        _payloadProcessor = payloadProcessor;
    }

    public string ProcessRequest()
    {
        _activityBoard.LogLaunchStatus("Server beginning to process request.");
        Log.Information($"Starting process for {_pipName}.");
        try
        {
            var requestContents = _requestController.GetRequestContents();
            _activityBoard.LogPayloadReceived(requestContents);

            var payload = _pipPayloadController.CreatePayloadFromRequest(requestContents);

            _payloadProcessor.ProcessPayload(payload);

            var responseContents = _requestController.SendResponse();
            _activityBoard.LogCompletedStatus("Server completed processing request.");

            return responseContents;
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