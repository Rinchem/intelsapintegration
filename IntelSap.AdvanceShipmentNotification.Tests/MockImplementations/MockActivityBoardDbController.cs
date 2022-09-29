using ChemStarDatabaseHelper.Database;
using Microsoft.EntityFrameworkCore;

namespace IntelSap.AdvanceShipmentNotification.Tests.MockImplementations;

public class MockActivityBoardDbController : DbController
{
    public MockActivityBoardDbController(DbContextFactory createNewDbContext) : base(createNewDbContext)
    {
    }

    public MockActivityBoardDbController(DbContextOptions options) : base(options)
    {
    }

    public void CreateProgramStatusEntry()
    {

    }
}