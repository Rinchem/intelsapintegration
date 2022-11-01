using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarEmailHelper;
using ChemStarWmsDataHelper;
using IntelSap.Common;
using IntelSap.Common.Inbound;
using IntelSap.WasteUpdate._4C1;
using IntelSap.WasteUpdate.DataAccessor;
using IntelSap.WasteUpdate.Domain;
using IntelSap.WasteUpdate.Payload;
using Microsoft.EntityFrameworkCore;

namespace IntelSap.WasteUpdate;

public static class Inbound4C1ServiceBuilder
{
    private static readonly DbContextOptionsBuilder<WmsDbContext> WmsOptionsBuilder =
        new DbContextOptionsBuilder<WmsDbContext>().UseSqlServer(Configuration.WmsConnectionString);

    private static readonly DbContextOptionsBuilder ActivityBoardOptionsBuilder =
        new DbContextOptionsBuilder().UseSqlite(Configuration.ActivityBoardConnectionString);

    public static InboundPipService<WasteUpdateEntity> Build4C1Controller
    (
        IEmailController emailController
    ) =>
        new(new InboundPipServiceOptions {PipName = "Waste Update (4C1)"},
            emailController,
            MigrateActivityBoard(ActivityBoardOptionsBuilder.Options),
            new Pip4C1PayloadConverter(),
            new Payload4C1Processor(
                new WmsInventoryAccessor(new WmsDbContext(WmsOptionsBuilder.Options))));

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