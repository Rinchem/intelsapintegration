using ChemStarDatabaseHelper.HelperClasses;
using IntelSap.Common.ReservationId.Models;
using Microsoft.EntityFrameworkCore;

namespace IntelSap.Common.ReservationId;

/// <summary>
/// This database context represents a session with the ProgramStatus Database
/// and can be used to query and save instances of your entities(database tables).
/// </summary>
public sealed class ReservationIdDbContext : FluxDbContext
{
    public DbSet<ReservationIdStorage> ReservationIdStorages { get; set; }

    private readonly string _dbConnection;

    public ReservationIdDbContext()
    {
        //TODO TEMP
        _dbConnection = "DataSource=C:\\Users\\eschweitzer\\OneDrive - Rinchem\\Documents\\repos\\Databases\\IntelSap.3B12R.ReservationIdStorage.sqlite";
    }

#pragma warning disable CS8618
    public ReservationIdDbContext(string dbConnection)
    {
        _dbConnection = dbConnection;
        // Migrate the database
        Database.Migrate();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite(_dbConnection);
        }
    }
}