using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarDatabaseHelper.Database.Models.Action;
using ChemStarDatabaseHelper.Database.Models.ProgramStatus;
using Microsoft.EntityFrameworkCore;

namespace IntelSap.Common;

/// <summary>
/// An API to make activity board usage consistent and concise in code.
/// </summary>
public static class ActivityBoard
{
    public static void LogPayloadSent(this IDbController activityBoard, string payload) =>
        activityBoard.UpsertActionEntry(new ActionStatus("Update", "Sent", "", payload));

    public static void LogPayloadReceived(this IDbController activityBoard, string payload) =>
        activityBoard.UpsertActionEntry(new ActionStatus("Request", "Received", "", payload));

    public static void LogLaunchStatus(this IDbController activityBoard, string message) =>
        LogStatus(activityBoard, "Launching", message);

    public static void LogFailedStatus(this IDbController activityBoard, string message) =>
        LogStatus(activityBoard, "Failed", message);

    public static void LogCompletedStatus(this IDbController activityBoard, string message) =>
        LogStatus(activityBoard, "Completed", message);

    private static void LogStatus(IDbController activityBoard, string status, string message) =>
        activityBoard.CreateProgramStatusEntry(new ProgramStatus(status, message));

    /// <summary>
    /// Initializes the connection to the database which will be your activity board.
    /// </summary>
    /// <param name="options"></param>
    /// <returns>A IDbController that has been set up as an activity board.</returns>
    /// <exception cref="ChemStarTechnicalException"></exception>
    public static IDbController MigrateActivityBoard(DbContextOptions options)
    {
        try
        {
            var activityBoardDbController = new DbController(options);
            activityBoardDbController.MigrateDatabase();
            return activityBoardDbController;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to migrate activity board database.", e);
        }
    }
}