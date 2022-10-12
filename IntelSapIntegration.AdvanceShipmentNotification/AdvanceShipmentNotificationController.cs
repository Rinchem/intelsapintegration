using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using ChemStarEmailHelper;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common.ReservationId;
using IntelSapIntegration.AdvanceShipmentNotification.Database.Wms;
using IntelSapIntegration.AdvanceShipmentNotification.Pip;
using IntelSapIntegration.AdvanceShipmentNotification.RnifSender;
using Serilog;

namespace IntelSapIntegration.AdvanceShipmentNotification;

/// <summary>
/// Responsible for handling the overall flow of the program with regards to the 3B2 data.
/// </summary>
public class AdvanceShipmentNotificationController
{
    private readonly IEmailController _emailController;
    private readonly IWmsOrdersController _wmsOrdersController;
    private readonly IDbController _activityBoardDbController;
    private readonly bool _isFinal3B2;
    private readonly IReservationIdDbController _reservationDbController;
    private readonly int _orderLimit;
    private bool _didFailuresOccur;

    /// <param name="emailController">Used for handling email functionality with the EmailOptions section in AppSettings.</param>
    /// <param name="wmsOrdersController">Used for handling the functionality in communicating with the WmsDbController.</param>
    /// <param name="activityBoardDbController">Used for handling access to the SQLite database containing monitoring logs of program execution.</param>
    /// <param name="isFinal3B2">Boolean detailing whether this program is being run as an Initial or Final run of a 3B2 processing.</param>
    /// <param name="reservationDbController">Used for handling access to the SQLite database containing access to the ReservationIdStorage table.</param>
    /// <param name="orderLimit"></param>
    public AdvanceShipmentNotificationController(IEmailController emailController,
        IWmsOrdersController wmsOrdersController,
        IDbController activityBoardDbController,
        bool isFinal3B2,
        IReservationIdDbController reservationDbController,
        int orderLimit)
    {
        _emailController = emailController;
        _wmsOrdersController = wmsOrdersController;
        _activityBoardDbController = activityBoardDbController;
        _isFinal3B2 = isFinal3B2;
        _reservationDbController = reservationDbController;
        _orderLimit = orderLimit;
    }

    /// <summary>
    /// Starts the flow of 3B2 handling.
    /// </summary>
    public void Start()
    {
        var which3B2 = Configuration.IsFinal3B2 ? "Final" : "Initial";
        Log.Information(
            $"Beginning processing {which3B2} 3B2 Advance Shipment Notifications for open Quickshipper orders.");

        // Pulls Quickshipper orders from WMS db.
        List<WmsOrderV1> ordersToBeShipped;
        try
        {
            ordersToBeShipped = _wmsOrdersController.PullNewOrders(_orderLimit);
            Log.Debug(
                $"Total orders found: {ordersToBeShipped.Count} out of order limit {_orderLimit}");
        }
        catch (Exception e)
        {
            const string msg = "Failure to return Quickshipper orders from WMS.";
            Log.Error(e, msg);
            _emailController.TrySendTechnicalSupportEmail(msg);
            _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Failed", msg));
            return;
        }

        foreach (var order in ordersToBeShipped)
        {
            try
            {
                ProcessOrder(order);
            }
            catch (ChemStarTechnicalException ex)
            {
                _didFailuresOccur = true;
                Log.Error(ex, ex.Message + "\n" + ex.InnerException?.StackTrace);
                _emailController.TrySendTechnicalSupportEmail(ex.Message);
                _activityBoardDbController.CreateProgramStatusEntry(
                    new ProgramStatus("Failed", ex.Message));
            }
        }
    }

    private void ProcessOrder(WmsOrderV1 order)
    {
        // Create 3B2.
        var pipToBeSent = PipConverter.CreatePipFromOrder(order);

        // Store Order# or Res# into local DB. (Depending on 3B2-type.)
        // StoreDataToReservationIdDb(pipToBeSent); // TODO Method content StoreDataToReservationIdDb currently pasted into this method. Will fix later.

        // ********
        // TestEnvironmentOverride lets you override your current ENV settings to manually test Order#s.
        string orderNumber;
        if (Configuration.TestEnvironmentOverride)
        {
            Log.Debug("Overriding OrderNumber with TestEnvironmentOverride settings.");
            orderNumber = Configuration.TestOrderNumber;
        }
        else
        {
            orderNumber = pipToBeSent.AdvancedShipmentNotification.Shipment.ShipmentIdentifier
                .ProprietaryReferenceIdentifier;
        }

        if (!_isFinal3B2)
        {
            Log.Debug(
                $"Preparing to store OrderNumber {orderNumber} into ReservationIdStorage database.");
            _reservationDbController.StoreOrderNumber(orderNumber);
        }
        else
        {
            Log.Debug(
                $"Preparing to retrieve ReservationId from ReservationIdStorage database for OrderNumber {orderNumber}.");
            var reservationNumber = _reservationDbController.RetrieveReservationNumber(orderNumber);
            pipToBeSent.ThisDocumentIdentifier.ProprietaryDocumentIdentifier =
                reservationNumber; // TODO Add res# to PIP. Not sure this field is correct.
        }
        // *********

        // Send 3B2 out to Intel.
        RnifSenderController rnifSenderController = new(pipToBeSent, _activityBoardDbController);
        rnifSenderController.SendOut3B2();

        // Program finished, log final entry.
        var msg = _didFailuresOccur
            ? "3B2 run complete, with failures."
            : "Successful 3B2 run complete. No failures.";
        _activityBoardDbController.CreateProgramStatusEntry(new ProgramStatus("Completed.", msg));
    }

    // private void StoreDataToReservationIdDb(Pip.Models._3B2.AdvanceShipmentNotification pip)
    // {
    //     try
    //     {
    //         // TestEnvironmentOverride lets you override your current ENV settings to manually test Order#s.
    //         string orderNumber;
    //         if (Configuration.TestEnvironmentOverride)
    //         {
    //             orderNumber = Configuration.TestOrderNumber;
    //         }
    //         else
    //         {
    //             orderNumber = pip.AdvancedShipmentNotification.Shipment.ShipmentIdentifier
    //                 .ProprietaryReferenceIdentifier;
    //         }
    //
    //         if (!_isFinal3B2)
    //         {
    //             Log.Debug($"Preparing to store OrderNumber {orderNumber} into ReservationIdStorage database.");
    //             _reservationDbController.StoreOrderNumber(orderNumber);
    //         }
    //         else
    //         {
    //             Log.Debug($"Preparing to retrieve ReservationId from ReservationIdStorage database for OrderNumber {orderNumber}.");
    //             var reservationNumber = _reservationDbController.RetrieveReservationNumber(orderNumber);
    //             // pip.AdvancedShipmentNotification = reservationNumber; // TODO Add res# to PIP.
    //         }
    //     }
    //     catch (Exception e)
    //     {
    //         throw new ChemStarTechnicalException("Failed interaction with ReservationIdStorage database.", e);
    //     }
    // }
}