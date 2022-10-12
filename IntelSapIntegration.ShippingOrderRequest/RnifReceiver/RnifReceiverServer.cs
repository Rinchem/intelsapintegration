using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.Action;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using ChemStarEmailHelper;
using IntelSap.Common.ReservationId;
using IntelSapIntegration.ShippingOrderRequest.Pip;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSapIntegration.ShippingOrderRequest.RnifReceiver;

/// <summary>
/// Handles the general flow of the steps to handle the incoming 3B12R message.
/// </summary>
public class RnifReceiverServer
{
    private readonly IEmailController _emailController;
    private readonly Rnifreceiver _rnifReceiver;
    private readonly IDbController _activityBoardDbController;
    private readonly IReservationIdDbController _reservationIdDbController;
    private ActionStatus _action;

    public RnifReceiverServer(
        HttpContext httpContext,
        IEmailController emailController,
        IDbController activityBoardDbController,
        IReservationIdDbController reservationIdDbController)
    {
        _emailController = emailController;
        _activityBoardDbController = activityBoardDbController;
        _reservationIdDbController = reservationIdDbController;
        _rnifReceiver = new Rnifreceiver(httpContext);

        // Log ProgramStatus entry.
        _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Launching",
            "Server beginning to process request"));
    }

    /// <summary>
    /// Parse in the Rnif request. Turn the service content into a PIP object. Update local DB,
    /// and then send response if necessary.
    /// </summary>
    public void ProcessRequest()
    {
        try
        {
            ParseInRequest();

            var pipToBeSent = PipConverter.DeserializeIntoPip(_rnifReceiver.ServiceContent);
            var reservationNumber =
                pipToBeSent.ShippingOrder.OrderInformation.OrderNumber
                    .ProprietaryDocumentIdentifier;
            var orderNumber = pipToBeSent.ThisDocumentIdentifier.ProprietaryDocumentIdentifier;

            // Store Reservation # from 3B12R in SQLite DB based on associated Order #.
            Log.Debug($"Storing reservationId {reservationNumber} for OrderNumber {orderNumber}");
            _reservationIdDbController.StoreReservationId(orderNumber,
                reservationNumber); // TODO attach to actual Order/Res#'s.

            // TODO - likely only one will remain in end either Sync or Asynch
            if (_rnifReceiver.ResponseType == RnifreceiverResponseTypes.rtAsync)
                new RnifResponder().SendAsynchronousResponse(_rnifReceiver);
            else
                new RnifResponder().SendSynchronousResponse(_rnifReceiver);

            _action.SetStatus("Request", "Acknowledgement sent.", "");
            _activityBoardDbController.UpsertActionEntry(_action);

            // Program complete. Log entry.
            Log.Information("Server completed processing request.");
            _activityBoardDbController.CreateProgramStatusEntry(
                new ProgramStatus("Completed", "Server completed processing request"));
        }
        catch (ChemStarTechnicalException ex)
        {
            Log.Error(ex, ex.Message);
            _emailController.TrySendTechnicalSupportEmail(ex.Message);
            _activityBoardDbController.CreateProgramStatusEntry(
                new ProgramStatus("Failed", ex.Message));
        }
    }

    /// <summary>
    /// Breaks apart the incoming HTTP request into diff pieces of the RnifReceiver.
    /// After parse request successfully runs, individual properties should be callable.
    /// </summary>
    private void ParseInRequest()
    {
        try
        {
            _rnifReceiver.ReadRequest();
            _rnifReceiver.ParseHeaders();
            _rnifReceiver.ParseRequest();

            // Log received content into ActivityBoard database. TODO - might need to be more than ServiceContent?
            _action = new ActionStatus("Request", "Received", "Waiting to send Acknowledgement.",
                _rnifReceiver.ServiceContent);
            _activityBoardDbController.UpsertActionEntry(_action);
            Log.Debug("Parsed request. Service Content:\n" + _rnifReceiver.ServiceContent + "\n");
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to parse request from HttpContext.", e);
        }
    }
}