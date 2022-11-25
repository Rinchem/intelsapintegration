using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.Action;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using Microsoft.EntityFrameworkCore;

namespace IntelSap.Common;

/// <summary>
/// An API to make activity board usage consistent and concise in code.
/// </summary>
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

    public void LogLaunchStatus(string message) => LogStatusMessage("Launching", message);

    public void LogFailedStatus(string message) => LogStatusMessage("Failed", message);

    public void LogCompletedStatus(string message) => LogStatusMessage("Completed", message);

    private void LogStatusMessage(string status, string message) =>
        ActivityBoardController.CreateProgramStatusEntry(new ProgramStatus(status, message));

    /// <summary>
    /// Initializes the connection to the database which will be your activity board.
    /// </summary>
    /// <param name="options"></param>
    /// <returns>An instance of this class for interfacing with the activity board.</returns>
    /// <exception cref="ChemStarTechnicalException"></exception>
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