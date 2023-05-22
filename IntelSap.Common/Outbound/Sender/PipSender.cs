using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.Action;
using Microsoft.Extensions.Configuration;
using nsoftware.IPWorksEDI;
using Serilog;

namespace IntelSap.Common.Outbound.Sender;

/// <summary>
///     Class used to handle interactions between the RNIFSender object within the
///     RosettaNet library. It essentially takes in a list of 4B2 PIP objects, configures
///     the sender and sends them out to the awaiting party(i.e. customer).
/// </summary>
public class PipSender : IPipSender
{
    private readonly IConfigurationSection _config;
    private readonly IDbController _activityBoardDbController;

    public PipSender(IConfigurationSection config, IDbController activityBoardDbController)
    {
        _config = config;
        _activityBoardDbController = activityBoardDbController;
    }

    public void Send(string serviceContent)
    {
        try
        {
            var rnifSender = RnifSenderBuilder.Build(_config, serviceContent);

            var action = CreateSendingPipActionStatus(rnifSender);
            try
            {
                SendRnifRequest(rnifSender);
                UpdateSendingPipActionStatusAsSuccessful(action);
            }
            catch (Exception ex)
            {
                UpdateSendingPipActionStatusAsUnsuccessful(action, ex);
                throw;
            }
        }
        catch (ChemStarTechnicalException e)
        {
            throw new ChemStarTechnicalException("Failed to successfully send out 4B2.", e);
        }
    }

    private static void SendRnifRequest(Rnifsender rnifSender)
    {
        Log.Debug($"Posting RNIF message to CustomerURL: {rnifSender.URL}");
        rnifSender.Post();

        Log.Debug("RequestHeaders: \n" + rnifSender.Config("RequestHeaders") + "\n");
        Log.Debug("RequestBody: \n" + rnifSender.Config("RequestBody") + "\n");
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

    private void UpdateSendingPipActionStatusAsSuccessful(ActionStatus? action)
    {
        if (action == null) return;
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

    private void UpdateSendingPipActionStatusAsUnsuccessful(ActionStatus? action, Exception ex)
    {
        if (action == null) return;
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