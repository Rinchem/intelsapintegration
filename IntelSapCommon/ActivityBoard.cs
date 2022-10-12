using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.Action;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using Microsoft.EntityFrameworkCore;

namespace IntelSapCommon;

public class ActivityBoard
{
    private readonly IDbController _activityBoardController;

    public ActivityBoard(IDbController activityBoardController) =>
        _activityBoardController = activityBoardController;

    // TODO: Confirm ActionStatus contents
    public void LogPayloadSent(string payload) =>
        _activityBoardController.UpsertActionEntry(
            new ActionStatus("Update", "Sent", "", payload));

    public void LogPayloadReceived(string payload) =>
        _activityBoardController.UpsertActionEntry(
            new ActionStatus("Request", "Received", "", payload));

    public void LogLaunchStatus(string message) => LogStatusMessage("Launching", message);

    public void LogFailedStatus(string message) => LogStatusMessage("Failed", message);

    public void LogCompletedStatus(string message) => LogStatusMessage("Completed", message);

    private void LogStatusMessage(string status, string message) =>
        _activityBoardController.CreateProgramStatusEntry(new ProgramStatus(status, message));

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