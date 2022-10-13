using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.Action;
using IntelSap.Common;
using IntelSap.PurchaseOrderConfirmation._4B2.Models;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.PurchaseOrderConfirmation._4B2;

/// <summary>
///     Class used to handle interactions between the RNIFSender object within the
///     RosettaNet library. It essentially takes in a list of 4B2 PIP objects, configures
///     the sender and sends them out to the awaiting party(i.e. customer).
/// </summary>
public class Pip4B2Sender
{
    private readonly IDbController _activityBoardDbController;

    public Pip4B2Sender(IDbController activityBoardDbController)
    {
        _activityBoardDbController = activityBoardDbController;
    }

    public void SendOut4B2(ShipmentReceiptNotification shipmentReceipt)
    {
        try
        {
            var rnifSender = BuildRnifSender(shipmentReceipt);

            var action = CreateSendingPipActionStatus(rnifSender);
            try
            {
                SendRnifRequest(rnifSender);
                UpdateSendingPipActionStatusAsSuccessful(action);
            }
            catch (Exception ex)
            {
                UpdateSendingPipActionStatusAsUnuccessful(action, ex);
                throw;
            }
        }
        catch (ChemStarTechnicalException e)
        {
            throw new ChemStarTechnicalException("Failed to successfully send out 4B2.", e);
        }
    }

    /// <summary>
    ///     In order to send out notifications you must configure the headers
    ///     for the RNIF transfer and attach the PIP as a string to the ServiceContent property.
    /// </summary>
    private static Rnifsender BuildRnifSender(ShipmentReceiptNotification shipmentReceipt)
    {
        Log.Information("Configuring RnifSender to send 4B2 Shipment Receipt for order " +
                        $"{shipmentReceipt.ThisDocumentIdentifier.ProprietaryDocumentIdentifier}");

        var now = DateTime.Now.ToString("yyyyMMddThhmmss.sssZ");
        var rnifSender = new Rnifsender
        {
            ResponseType = RnifsenderResponseTypes.rtAsync,
            // Preamble Header
            StandardName = Configuration.StandardName,
            StandardVersion = Configuration.StandardVersion,
            // Delivery Header
            SecureTransportRequired = Configuration.SecureTransportRequired,
            MessageDateTime = now,
            MessageReceiverId = Configuration.MessageReceiverId,
            MessageSenderId = Configuration.MessageSenderId,
            MessageTrackingId = Configuration.MessageTrackingId + now,
            // Service Header
            ActionMessage = true,
            SignalMessage = false,
            ReplyMessage = false,
            //Additional
            BusinessActivity = Configuration.BusinessActivity,
            // Sign the data.
            SignerCert = new Certificate(CertStoreTypes.cstPFXFile,
                Configuration.RinchemCertificateWithKey,
                Configuration.PrivateKeyPassword,
                "*"),
            // Assign customer endpoint.
            URL = Configuration.IntelApiConnection,
            // Attach 4B2 as payload.
            ServiceContent = Pip4B2Converter.ConvertPipToString(shipmentReceipt)
        };
        Log.Debug(CommonMethods.LogEntireSenderPayload(rnifSender));

        return rnifSender;
    }

    private static void SendRnifRequest(Rnifsender rnifSender)
    {
        Log.Debug($"Posting RNIF message to CustomerURL: {rnifSender.URL}");
        rnifSender.Post();
    }

    private ActionStatus? CreateSendingPipActionStatus(Rnifsender rnifSender)
    {
        try
        {
            Log.Debug("Creating action status for sending the PIP.");
            var action = new ActionStatus("Outbound", "Sending", "Service Content Payload", rnifSender.ServiceContent);
            _activityBoardDbController.UpsertActionEntry(action);
            return action;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Failed to create action status.");
            return null;
        }
    }

    private void UpdateSendingPipActionStatusAsSuccessful(ActionStatus action)
    {
        try
        {
            Log.Debug("Updating action status as successful.");
            action.SetStatus("Sent", "Payload sent", "");
            _activityBoardDbController.UpsertActionEntry(action);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Failed to update action status as successful.");
        }
    }

    private void UpdateSendingPipActionStatusAsUnuccessful(ActionStatus action, Exception ex)
    {
        try
        {
            Log.Debug("Updating action status as unsuccessful.");
            action.SetStatus("Sent", "Payload send failed", ex.Message);
            _activityBoardDbController.UpsertActionEntry(action);
        }
        catch (Exception ex2)
        {
            Log.Warning(ex2, "Failed to update action status as unsuccessful.");
        }
    }
}