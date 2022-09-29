using ChemStarDatabaseHelper.Database;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IntelSapIntegration.AdvanceShipmentNotification.Database.ActivityBoard;

public class ActivityBoard
{
    public DbController ConnectToDatabase(string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder();
        optionsBuilder.UseSqlite(connectionString);
        var dbController = new DbController(optionsBuilder.Options);
        dbController.MigrateDatabase();
        Log.Debug($"Connected to SQLite DB at: {connectionString}");

        return dbController;
    }
}