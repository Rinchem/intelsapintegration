using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.Action;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using Microsoft.EntityFrameworkCore;

namespace IntelSap.Common;

public class ActivityBoard
{
    public IDbController ActivityBoardController { get; }

    public ActivityBoard(IDbController activityBoardController) =>
        ActivityBoardController = activityBoardController;

    public void LogPayloadSent(string payload) =>
        ActivityBoardController.UpsertActionEntry(
            new ActionStatus("Update", "Sent", "", payload));

    public void LogPayloadReceived(string payload) =>
        ActivityBoardController.UpsertActionEntry(
            new ActionStatus("Request", "Received", "", payload));

    /* TODO - Suggestion - Was kind of going back and fourth on these methods. It does look
     * nice having the shorthand to not call dbController.CreateProgr....etc, but it
     * also feels a little bit like double work going on here. i.e. We have a LogLaunchStatus
     * method which calls another method called LogStatusMessage, whos only purpose is to call
     * another method that logs into the DB. Feels a bit redundant to me vs. only having 
     * the individual method type call the CreateProgStatus, or by just having LogStatusMessage
     * and eliminating the 3 type specific and just writing in the message type.
     * 
     * Might just be personal pref though, so feel free to leave as-is.
     */
    public void LogLaunchStatus(string message) => LogStatusMessage("Launching", message);

    public void LogFailedStatus(string message) => LogStatusMessage("Failed", message);

    public void LogCompletedStatus(string message) => LogStatusMessage("Completed", message);

    private void LogStatusMessage(string status, string message) =>
        ActivityBoardController.CreateProgramStatusEntry(new ProgramStatus(status, message));

    public static ActivityBoard MigrateActivityBoard(DbContextOptions options)
    {
        try
        {
            var activityBoardDbController = new DbController(options);
            activityBoardDbController.MigrateDatabase();
            return new ActivityBoard(activityBoardDbController);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to migrate activity board database.", e);
        }
    }
}