using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.Action;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using ChemStarEmailHelper;
using IntelSap.Common;
using IntelSap.Common.ReservationId;
using IntelSap.ShippingOrderRequest._3B12R;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.ShippingOrderRequest.Request;

/// <summary>
/// Handles the general flow of the steps to handle the incoming 3B12R message.
/// </summary>
public class Request3B12RServer
{
    private readonly IEmailController _emailController;
    private readonly Rnifreceiver _rnifReceiver;
    private readonly IDbController _activityBoardDbController;
    private readonly IReservationIdDbController _reservationIdDbController;

    public Request3B12RServer(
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
        _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Launching", "Server beginning to process request"));
    }

    /// <summary>
    ///     Parse in the Rnif request. Turn the service content into a PIP object.
    ///     Update local DB, and then send response message.
    /// </summary>
    public void ProcessRequest()
    {
        try
        {
            ParseInRequest();
            ReadAndStore3B12Info();
            //HandleResponse();

            // Program complete.
            Log.Information("Server completed processing request.");
            _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Completed", "Server completed processing request"));
        }
        catch (ChemStarTechnicalException ex)
        {
            Log.Error(ex, ex.Message);
            _emailController.TrySendExceptionEmail(ex, ex.Message);
            _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Failed", ex.Message));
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
            Log.Debug($"Parsed request. \n{CommonMethods.LogEntireReceiverPayload(_rnifReceiver)}\n");
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to parse request from HttpContext.", e);
        }
    }

    private void ReadAndStore3B12Info()
    {
        var pipReceived = Pip3B12RConverter.DeserializeIntoPip(_rnifReceiver.ServiceContent);
        var reservationNumber = pipReceived.ShippingOrder.OrderInformation.OrderNumber.ProprietaryDocumentIdentifier;
        var orderNumber = pipReceived.ThisDocumentIdentifier.ProprietaryDocumentIdentifier;

        // Store Reservation # from 3B12R in SQLite DB based on associated Order #.
        Log.Information($"Storing reservationId {reservationNumber} for OrderNumber {orderNumber}");
        _reservationIdDbController.StoreReservationId(orderNumber, reservationNumber);
    }

    private void HandleResponse()
    {
        // Log received content into ActivityBoard database.
        var actionStatus = new ActionStatus("Request", "Received", "Waiting to send Acknowledgement.", CommonMethods.LogEntireReceiverPayload(_rnifReceiver));
        _activityBoardDbController.UpsertActionEntry(actionStatus);

        Request3B12RResponder.SendAsyncResponse(_rnifReceiver);

        actionStatus.SetStatus("Request", "Acknowledgement sent.", "");
        _activityBoardDbController.UpsertActionEntry(actionStatus);
    }
}