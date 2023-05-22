using ChemStarEmailHelper;
using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common;
using IntelSap.Common.Outbound;
using IntelSap.Common.Outbound.Sender;
using IntelSap.InventoryReconciliation._4C1;
using IntelSap.InventoryReconciliation.DataAccessor;
using Microsoft.EntityFrameworkCore;

namespace IntelSap.InventoryReconciliation;

internal class Outbound4C1ServiceBuilder
{
    private static readonly DbContextOptionsBuilder<WmsDbContext> WmsOptionsBuilder =
        new DbContextOptionsBuilder<WmsDbContext>().UseSqlServer(Configuration.WmsConnectionString);

    private static readonly DbContextOptionsBuilder ActivityBoardOptionsBuilder =
        new DbContextOptionsBuilder().UseSqlite(Configuration.ActivityBoardConnectionString);

    public static OutboundPipService<WmsInventoryV1> Build
    (
        IEmailController emailController
    )
    {
        var activityBoard = ActivityBoard.MigrateActivityBoard(ActivityBoardOptionsBuilder.Options);
        return new OutboundPipService<WmsInventoryV1>(
            "Inventory Reconciliation (4C1)",
            new WmsInventoryAccessor(new WmsDbContext(WmsOptionsBuilder.Options)),
            emailController,
            new InventorySnapshotConverter(),
            new PipSender(Configuration.RosettaNetOptions, activityBoard),
            activityBoard);
    }
}