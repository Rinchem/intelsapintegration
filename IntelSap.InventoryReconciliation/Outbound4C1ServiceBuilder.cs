using ChemStarEmailHelper;
using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common;
using IntelSap.Common.Outbound;
using IntelSap.InventoryReconciliation._4C1;
using IntelSap.InventoryReconciliation.DataAccessor;
using IntelSap.InventoryReconciliation.Sender;
using Microsoft.EntityFrameworkCore;
using nsoftware.IPWorksEDI;

namespace IntelSap.InventoryReconciliation;

internal class Outbound4C1ServiceBuilder
{
    private static readonly DbContextOptionsBuilder<WmsDbContext> WmsOptionsBuilder =
        new DbContextOptionsBuilder<WmsDbContext>().UseSqlServer(Configuration.WmsConnectionString);

    private static readonly DbContextOptionsBuilder ActivityBoardOptionsBuilder =
        new DbContextOptionsBuilder().UseSqlite(Configuration.ActivityBoardConnectionString);

    public static OutboundPipService<WmsInventoryV1, Rnifsender> Build
    (
        IEmailController emailController
    ) =>
        new("Inventory Reconciliation (4C1)",
            new WmsInventoryAccessor(new WmsDbContext(WmsOptionsBuilder.Options)),
            emailController,
            new InventorySnapshotConverter(),
            new SenderService<Rnifsender>(new Pip4C1Sender()),
            ActivityBoard.MigrateActivityBoard(ActivityBoardOptionsBuilder.Options));
}