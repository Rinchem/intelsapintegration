using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarEmailHelper;
using IntelSapCommon;
using IntelSapCommon.Inbound;
using Microsoft.EntityFrameworkCore;
using nsoftware.IPWorksEDI;
using WasteUpdate.Domain;
using WasteUpdate.Payload;
using WasteUpdate.Pip4C1;
using WasteUpdate.Request;

namespace WasteUpdate;

public static class InboundPipControllerBuilder
{
    private static readonly DbContextOptionsBuilder ActivityBoardOptionsBuilder =
        new DbContextOptionsBuilder().UseSqlite(Configuration.ActivityBoardConnectionString);

    public static InboundPipController<WasteUpdateEntity> Build4C1Controller
    (
        IEmailController emailController,
        HttpContext httpContext
    )
    {
        var activityBoard = MigrateActivityBoard(ActivityBoardOptionsBuilder.Options);

        return new InboundPipController<WasteUpdateEntity>(
            "Waste Update (4C1)",
            emailController,
            activityBoard,
            new RequestController(new Request4C1(new Rnifreceiver(httpContext))),
            new Pip4C1PayloadConverter(),
            new Payload4C1Processor()
        );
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