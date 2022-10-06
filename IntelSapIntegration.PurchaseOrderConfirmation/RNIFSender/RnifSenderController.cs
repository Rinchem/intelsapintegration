using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.Action;
using IntelSapIntegration.PurchaseOrderConfirmation.Pip;
using IntelSapIntegration.PurchaseOrderConfirmation.Pip.Models._4B2;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSapIntegration.PurchaseOrderConfirmation.RNIFSender;

/// <summary>
/// Class used to handle interactions between the RNIFSender object within the
/// RosettaNet library. It essentially takes in a list of 4B2 PIP objects, configures
/// the sender and sends them out to the awaiting party(i.e. customer).
/// </summary>
public class RnifSenderController
{
    private readonly Rnifsender _rnifSender;
    private readonly ShipmentReceiptNotification _shipmentReceipt;
    private readonly IDbController _activityBoardDbController;

#pragma warning disable CS8618

    public RnifSenderController(ShipmentReceiptNotification shipmentReceipt, IDbController activityBoardDbController)
    {
        _rnifSender = new Rnifsender();
        _shipmentReceipt = shipmentReceipt;
        _activityBoardDbController = activityBoardDbController;
        ConfigureHeaders();
    }

    /// <summary>
    /// In order to send out notifications you must configure the headers
    /// for the RNIF transfer and attach the PIP as a string to the ServiceContent property.
    /// </summary>
    public void SendOut4B2()
    {
        try
        {
            Log.Information("Configuring RnifSender to send 4B2 Shipment Receipt for order " +
                            $"{_shipmentReceipt.ThisDocumentIdentifier.ProprietaryDocumentIdentifier}");

            // Attach 4B2 as payload.
            var receipt = PipConverter.ConvertPipToString(_shipmentReceipt);
            _rnifSender.ServiceContent = receipt;

            // Log payload content.
            Log.Debug("Storing service content:\n" + _rnifSender.ServiceContent);
            var action = new ActionStatus("Outbound", "Sending", "Service Content Payload", _rnifSender.ServiceContent);
            _activityBoardDbController.UpsertActionEntry(action);
            //  TODO - might need to be more than ServiceContent?

            SendMessage();

            action.SetStatus("Sent", "Payload sent.", "");
            _activityBoardDbController.UpsertActionEntry(action);

            // //ReplyHeaders/Data are only populated in a synchronous response, else they are empty.
            // // Handle response. Note: This currently times out if Receiver does not send a response fairly quickly.
            // Log.Debug("\n\nReply Headers:\n" + _rnifSender.ReplyHeaders +
            //           "\r\nReply Data:\n" + _rnifSender.ReplyData);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to successfully send out 4B2.", e);
        }
    }

    // Build sender headers.
    private void ConfigureHeaders()
    {
        // Preamble Header
        _rnifSender.StandardName = Configuration.StandardName;
        _rnifSender.StandardVersion = Configuration.StandardVersion;
        // Delivery Header
        _rnifSender.SecureTransportRequired = Configuration.SecureTransportRequired;
        _rnifSender.MessageDateTime = DateTime.Now.ToString("yyyyMMddThhmmss.sssZ");
        _rnifSender.MessageReceiverId = Configuration.MessageReceiverId;
        _rnifSender.MessageSenderId = Configuration.MessageSenderId;
        _rnifSender.MessageTrackingId = Configuration.MessageTrackingId + _rnifSender.MessageDateTime;
        // Service Header
        _rnifSender.ActionMessage = true;
        _rnifSender.SignalMessage = false;
        _rnifSender.ReplyMessage = false;
        //Additional
        _rnifSender.BusinessActivity = "Notify of Shipment Receipt";
    }

    /// <summary>
    /// Once the headers of the RnifSender are configured to the destination,
    /// this method is called to apply certificates + send/post the message.
    /// </summary>
    private void SendMessage()
    {
        _rnifSender.ResponseType = RnifsenderResponseTypes.rtAsync;

        // Sign the data.
        _rnifSender.SignerCert = new Certificate(CertStoreTypes.cstPFXFile,
            Configuration.RinchemCertificateWithKey,
            Configuration.PrivateKeyPassword,
            "*");

        // _rnifSender.RecipientCert = new Certificate(Configuration.IntelCertificatePath);

        // If this property is specified and the message receipt is encrypted,
        // the receipt content (the response message) will be decrypted using the Certificate's private key.
        // _rnifSender.Certificate = new Certificate(CertStoreTypes.cstPFXFile,
        //     Configuration.RinchemCertificateWithKey,
        //     Configuration.PrivateKeyPassword,
        //     "*");

        // Assign customer endpoint.
        _rnifSender.URL = Configuration.IntelApiConnection;

        Log.Debug($"Posting RNIF message to CustomerURL: {_rnifSender.URL}");
        _rnifSender.Post();
    }
}