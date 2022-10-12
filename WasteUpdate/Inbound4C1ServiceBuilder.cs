using ChemStarCommon.Exceptions;
using ChemStarDatabaseHelper.Database;
using ChemStarEmailHelper;
using IntelSap.Common;
using IntelSap.Common.Inbound;
using IntelSap.WasteUpdate._4C1;
using IntelSap.WasteUpdate.Domain;
using IntelSap.WasteUpdate.Payload;
using IntelSap.WasteUpdate.Request;
using Microsoft.EntityFrameworkCore;
using nsoftware.IPWorksEDI;

namespace IntelSap.WasteUpdate;

public static class Inbound4C1ServiceBuilder
{
    private static readonly DbContextOptionsBuilder ActivityBoardOptionsBuilder =
        new DbContextOptionsBuilder().UseSqlite(Configuration.ActivityBoardConnectionString);

    public static InboundPipService<WasteUpdateEntity> Build4C1Controller
    (
        IEmailController emailController,
        HttpContext httpContext
    ) =>
        new("Waste Update (4C1)",
            emailController,
            MigrateActivityBoard(ActivityBoardOptionsBuilder.Options),
            new RequestService(new Request4C1(new Rnifreceiver(httpContext))),
            new Pip4C1PayloadConverter(),
            new Payload4C1Processor());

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