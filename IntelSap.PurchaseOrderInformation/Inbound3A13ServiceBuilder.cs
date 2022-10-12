using ChemStarCommon.Exceptions;
using ChemStarCoreApiHelper.EasyLinkImplementation;
using ChemStarEmailHelper;
using ChemStarFileHelper.Implementation;
using IntelSap.Common;
using IntelSap.Common.Inbound;
using IntelSap.PurchaseOrderInformation._3A13;
using IntelSap.PurchaseOrderInformation.Domain;
using IntelSap.PurchaseOrderInformation.Payload;
using IntelSap.PurchaseOrderInformation.Request;
using Microsoft.EntityFrameworkCore;
using nsoftware.IPWorksEDI;

namespace IntelSap.PurchaseOrderInformation;

public class Inbound3A13ServiceBuilder
{
    private static readonly DbContextOptionsBuilder ActivityBoardOptionsBuilder =
        new DbContextOptionsBuilder().UseSqlite(Configuration.ActivityBoardConnectionString);

    public static InboundPipService<PurchaseOrderEntity> Build3A13Controller
    (
        IEmailController emailController,
        HttpContext httpContext
    ) =>
        new("Purchase Order Information (3A13)",
            emailController,
            ActivityBoard.MigrateActivityBoard(ActivityBoardOptionsBuilder.Options),
            new RequestService(new Request3A13(new Rnifreceiver(httpContext))),
            new Pip3A13PayloadConverter(),
            new Payload3A13Processor(BuildEasyLinkMovementOrderController()));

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