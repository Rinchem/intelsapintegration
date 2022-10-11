using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarEmailHelper;
using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using IntelSapCommon;
using IntelSapCommon.Outbound;
using InventoryReconciliation.DataAccessor;
using InventoryReconciliation.Pip4C1;
using InventoryReconciliation.Sender;
using Microsoft.EntityFrameworkCore;
using nsoftware.IPWorksEDI;

namespace InventoryReconciliation;

internal class OutboundPipControllerBuilder
{
    private static readonly DbContextOptionsBuilder<WmsDbContext> WmsOptionsBuilder =
        new DbContextOptionsBuilder<WmsDbContext>().UseSqlServer(Configuration.WmsConnectionString);

    private static readonly DbContextOptionsBuilder ActivityBoardOptionsBuilder =
        new DbContextOptionsBuilder().UseSqlite(Configuration.ActivityBoardConnectionString);

    public static OutboundPipController<WmsInventoryV1, Rnifsender> Build4C1Controller
    (
        IEmailController emailController
    )
    {
        var activityBoard = MigrateActivityBoard(ActivityBoardOptionsBuilder.Options);

        return new OutboundPipController<WmsInventoryV1, Rnifsender>(
            "Inventory Reconciliation (4C1)",
            new WmsInventoryAccessor(new WmsDbContext(WmsOptionsBuilder.Options)),
            emailController,
            new Pip4C1PayloadController(),
            new PipSenderController<Rnifsender>(new Pip4C1RnifSender()),
            activityBoard);
    }

    private static ActivityBoard MigrateActivityBoard(DbContextOptions options)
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