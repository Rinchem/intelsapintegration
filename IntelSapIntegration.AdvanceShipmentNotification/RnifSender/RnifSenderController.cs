using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.Action;
using IntelSapIntegration.AdvanceShipmentNotification.Pip;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSapIntegration.AdvanceShipmentNotification.RnifSender;

/// <summary>
/// Class used to handle interactions between the RNIFSender object within the
/// RosettaNet library. It essentially takes in a list of 3B2 PIP objects, configures
/// the sender and sends them out to the awaiting party(i.e. customer).
/// </summary>
public class RnifSenderController
{
    private readonly Rnifsender _rnifSender;
    private readonly Pip.Models._3B2.AdvanceShipmentNotification _shipmentNotification;
    private readonly IDbController _activityBoardDbController;
    private ActionStatus _currentAction;

#pragma warning disable CS8618

    public RnifSenderController(Pip.Models._3B2.AdvanceShipmentNotification shipmentNotification, IDbController activityBoardDbController)
    {
        _rnifSender = new Rnifsender();
        _shipmentNotification = shipmentNotification;
        _activityBoardDbController = activityBoardDbController;
        ConfigureHeaders();
    }

    /// <summary>
    /// Attach the PIP to ServiceContent property and send to Intel endpoint.
    /// </summary>
    public void SendOut3B2()
    {
        try
        {
            // Attach 3B2 payload.
            var receipt = PipConverter.ConvertPipToString(_shipmentNotification);
            _rnifSender.ServiceContent = receipt;

            // Log payload content.
            Log.Debug("Storing service content:\n" + _rnifSender.ServiceContent);
            _currentAction = new ActionStatus("Outbound", "Sending", "Service Content Payload", _rnifSender.ServiceContent);
            _activityBoardDbController.UpsertActionEntry(_currentAction);
            //  TODO - might need to be more than ServiceContent?

            SendMessage();

            _currentAction.SetStatus("Sent", "Payload sent.", "");
            _activityBoardDbController.UpsertActionEntry(_currentAction);

            // //ReplyHeaders/Data are only populated in a synchronous response, else they are empty.
            // // Handle response. Note: This currently times out if Receiver does not send a response fairly quickly.
            // Log.Debug("\n\nReply Headers:\n" + _rnifSender.ReplyHeaders +
            //           "\r\nReply Data:\n" + _rnifSender.ReplyData);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to successfully send out 3B2.", e);
        }
    }

    // Build sender headers.
    public void ConfigureHeaders()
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
        //Additional fields
        _rnifSender.BusinessActivity = "Notify of Advanced Shipment";
    }

    /// <summary>
    /// Once the headers of the RnifSender are configured to the destination,
    /// this method is called to initiate the transfer.
    /// </summary>
    private void SendMessage()
    {
        _rnifSender.ResponseType = RnifsenderResponseTypes.rtAsync;

        // Sign the data.
        _rnifSender.SignerCert = new Certificate(CertStoreTypes.cstPFXFile,
            Configuration.RinchemCertificateWithKey,
            Configuration.PrivateKeyPassword,
            "*");

        // _rnifSender.SSLCert = new Certificate(Configuration.RinchemCertificatePath);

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