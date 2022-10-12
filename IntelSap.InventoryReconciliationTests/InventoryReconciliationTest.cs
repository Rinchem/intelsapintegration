using ChemStarEmailHelper;
using ChemStarWmsDataHelper.Models;
using InventoryReconciliation;
using InventoryReconciliation.DataAccessor;
using InventoryReconciliation.Pip4C1;
using InventoryReconciliation.Rnif;
using nsoftware.IPWorksEDI;

namespace InventoryReconciliationTests;

public class InventoryReconciliationTest
{
    private readonly List<WmsInventoryV1> _wmsInventory = new()
    {
        new WmsInventoryV1()
    };

    [Fact]
    public void GenerateFileFromWmsData()
    {
        var inventoryAccessorStub = new Mock<InventoryAccessor>();
        inventoryAccessorStub
            .Setup(x => x.FetchData())
            .Returns(_wmsInventory);

        var emailControllerStub = new Mock<EmailController>();

        var pipPayloadControllerStub = new Mock<Pip4C1PayloadController>();

        var pipSenderControllerStub = new Mock<PipSenderController<Rnifsender>>();

        var activityBoardStub = new Mock<ActivityBoard>();

        var inventoryController = new OutboundPipController<WmsInventoryV1, Rnifsender>(
            "Inventory Reconciliation (Pip4C1)",
            inventoryAccessorStub.Object,
            emailControllerStub.Object,
            pipPayloadControllerStub.Object,
            pipSenderControllerStub.Object,
            activityBoardStub.Object);
        inventoryController.ProcessPayload();
    }
}