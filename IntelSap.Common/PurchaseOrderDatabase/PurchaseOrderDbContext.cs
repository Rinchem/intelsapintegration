using ChemStarDatabaseHelper.HelperClasses;
using IntelSap.Common.PurchaseOrderDatabase.Models;
using Microsoft.EntityFrameworkCore;

namespace IntelSap.Common.PurchaseOrderDatabase;

/// <summary>
///     This database context represents a session with the ProgramStatus Database
///     and can be used to query and save instances of your entities(database tables).
/// </summary>
public sealed class PurchaseOrderDbContext : FluxDbContext
{
    public PurchaseOrderDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<PurchaseOrder> PurchaseOrderHeaders { get; set; } = null!;
    public DbSet<PurchaseOrderLineItem> PurchaseOrderLineItems { get; set; } = null!;


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<PurchaseOrder>().HasKey(o => o.Id);
        modelBuilder.Entity<PurchaseOrderLineItem>().HasKey(o => o.Id);
        modelBuilder.Entity<PurchaseOrder>()
            .HasMany(o => o.LineItems)
            .WithOne(l => l.Header)
            .HasPrincipalKey(o => o.Id)
            .HasForeignKey(l => l.PurchseOrderHeaderId);
    }
}