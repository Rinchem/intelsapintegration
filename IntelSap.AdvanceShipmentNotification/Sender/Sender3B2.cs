using System.Text;
using System.Xml;
using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.Action;
using IntelSap.AdvanceShipmentNotification._3B2;
using IntelSap.Common;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.AdvanceShipmentNotification.Sender;

/// <summary>
/// Class used to handle interactions between the RNIFSender object within the
/// RosettaNet library. It essentially takes in a list of 3B2 PIP objects, configures
/// the sender and sends them out to the awaiting party(i.e. customer).
/// </summary>
public class Sender3B2
{
    private readonly Rnifsender _rnifSender;
    private readonly _3B2.Models.AdvanceShipmentNotification _shipmentNotification;
    private readonly IDbController _activityBoardDbController;

#pragma warning disable CS8618

    public Sender3B2(_3B2.Models.AdvanceShipmentNotification shipmentNotification, IDbController activityBoardDbController)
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
            var pipAsAString = Pip3B2Converter.ConvertPipToString(_shipmentNotification);
            _rnifSender.ServiceContent = pipAsAString;

            Log.Debug("ContentOverride?: " + Configuration.ServiceContentOverride);
            if (Configuration.ServiceContentOverride)
            {
                var file = File.ReadAllText(Configuration.PathToOverrideFile, Encoding.UTF8);
                var doc = new XmlDocument();
                doc.LoadXml(file);

                Log.Debug("Overriding Service Content with: " + Configuration.PathToOverrideFile);
                _rnifSender.ServiceContent = doc.OuterXml;
            }

            Log.Debug(CommonMethods.LogEntireSenderPayload(_rnifSender));
            var action = new ActionStatus("Outbound", "Sending", "Service Content Payload", _rnifSender.ServiceContent);
            _activityBoardDbController.UpsertActionEntry(action);
            //  TODO - might need to be more than ServiceContent?

            SendMessage();

            action.SetStatus("Sent", "Payload sent.", "");
            _activityBoardDbController.UpsertActionEntry(action);

            // ReplyHeaders/Data are only populated in a synchronous response, else they are empty.
            // Handle response. Note: This currently times out if Receiver does not send a response fairly quickly.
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