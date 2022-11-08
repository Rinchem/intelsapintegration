using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using ChemStarEmailHelper;
using IntelSap.Common;
using IntelSap.Common.ReservationId;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.ShippingOrderRequest;

/// <summary>
/// Handles the general flow of the steps to handle the incoming 3B12R message.
/// </summary>
public class Request3B12RServer
{
    private readonly IEmailController _emailer;
    private readonly Rnifreceiver _rnifReceiver;
    private readonly IDbController _activityBoardDb;
    private readonly IReservationIdDb _reservationIdDb;

    public Request3B12RServer(
        HttpContext httpContext,
        IEmailController emailer,
        IDbController activityBoardDb,
        IReservationIdDb reservationIdDb)
    {
        _emailer = emailer;
        _activityBoardDb = activityBoardDb;
        _reservationIdDb = reservationIdDb;
        _rnifReceiver = new Rnifreceiver(httpContext);
        _activityBoardDb.CreateProgramStatusEntry(new ProgramStatus("Launching", "Server beginning to process request"));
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
            var pipReceived = PipConverter.DeserializeIntoPip<_3B12R.Models.ShippingOrderRequest>(_rnifReceiver.ServiceContent);
            StoreReservationId(pipReceived);

            Log.Information("Server completed processing request.");
            _activityBoardDb.CreateProgramStatusEntry(new ProgramStatus("Completed", "Server completed processing request"));
        }
        catch (ChemStarTechnicalException ex)
        {
            Log.Error(ex, ex.Message);
            _emailer.TrySendExceptionEmail(ex, ex.Message);
            _activityBoardDb.CreateProgramStatusEntry(new ProgramStatus("Failed", ex.Message));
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

    /// <summary>
    ///     Store Reservation # from 3B12R in SQLite DB based on associated Order #.
    /// </summary>
    /// <param name="pipReceived"></param>
    public void StoreReservationId(_3B12R.Models.ShippingOrderRequest pipReceived)
    {
        var intelReservationId = pipReceived.ShippingOrder.OrderInformation.OrderNumber.ProprietaryDocumentIdentifier;
        var clientOnlyReservationValue = pipReceived.ShippingOrder.ShipmentInformation.ShipTo.PartnerDescription
            .BusinessDescription.BusinessName.FreeFormText;
        var clientOnlyReservationId = int.Parse(clientOnlyReservationValue.Replace("QS", ""));

        Log.Information($"Storing ReservationId {intelReservationId} for OrderNumber {clientOnlyReservationValue}");
        _reservationIdDb.StoreReservationId(clientOnlyReservationId, intelReservationId);
    }
}