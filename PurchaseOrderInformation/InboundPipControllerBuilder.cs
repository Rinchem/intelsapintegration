using ChemStarCommon.Exceptions;
using ChemStarCoreApiHelper.EasyLinkImplementation;
using ChemStarDatabaseHelper.Database;
using ChemStarEmailHelper;
using ChemStarFileHelper.Implementation;
using IntelSapCommon;
using IntelSapCommon.Inbound;
using Microsoft.EntityFrameworkCore;
using nsoftware.IPWorksEDI;
using PurchaseOrderInformation.Domain;
using PurchaseOrderInformation.Payload;
using PurchaseOrderInformation.Pip3A13;
using PurchaseOrderInformation.Request;

namespace PurchaseOrderInformation;

public class InboundPipControllerBuilder
{
    private static readonly DbContextOptionsBuilder ActivityBoardOptionsBuilder =
        new DbContextOptionsBuilder().UseSqlite(Configuration.ActivityBoardConnectionString);

    public static InboundPipController<PurchaseOrderInformationEntity> Build3A13Controller
    (
        IEmailController emailController,
        HttpContext httpContext
    )
    {
        var activityBoard = MigrateActivityBoard(ActivityBoardOptionsBuilder.Options);
        var movementOrderController = BuildEasyLinkMovementOrderController();

        return new InboundPipController<PurchaseOrderInformationEntity>(
            "Purchase Order Information (3A13)",
            emailController,
            activityBoard,
            new RequestController(new Request3A13(new Rnifreceiver(httpContext))),
            new Pip3A13PayloadConverter(),
            new Payload3A13Processor(movementOrderController));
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

    private static EasyLinkMovementOrderController BuildEasyLinkMovementOrderController()
    {
        try
        {
            var fileController = new SftpFileController(
                Configuration.ServerHost,
                Configuration.ServerPort,
                Configuration.ServerUsername,
                Configuration.ServerPassword);
            return new EasyLinkMovementOrderController(
                Configuration.EasyLinkCredentials,
                fileController,
                Configuration.EasyLinkPayloadDirectory);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException(
                "Failed to create the EasyLinkMovementOrderController.", e);
        }
    }
}