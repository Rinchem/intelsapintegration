using ChemStarEmailHelper;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common;
using IntelSap.Common.Outbound;
using IntelSap.InventoryReconciliation._4C1;
using IntelSap.InventoryReconciliation.DataAccessor;
using nsoftware.IPWorksEDI;

namespace IntelSap.InventoryReconciliationTests;

public class InventoryReconciliationTest
{
    private readonly List<WmsInventoryV1> _wmsInventory = new()
    {
        new WmsInventoryV1()
    };

    [Fact]
    public void GenerateFileFromWmsData()
    {
        var inventoryAccessorStub = new Mock<WmsInventoryAccessor>();
        inventoryAccessorStub
            .Setup(x => x.FetchData())
            .Returns(_wmsInventory);

        var emailControllerStub = new Mock<EmailController>();

        var snapshotConverterStub = new Mock<InventorySnapshotConverter>();

        var senderServiceStub = new Mock<SenderService<Rnifsender>>();

        var activityBoardStub = new Mock<ActivityBoard>();

        var inventoryReconciliationService = new OutboundPipService<WmsInventoryV1, Rnifsender>(
            "Inventory Reconciliation (Pip4C1)",
            inventoryAccessorStub.Object,
            emailControllerStub.Object,
            snapshotConverterStub.Object,
            senderServiceStub.Object,
            activityBoardStub.Object);
        inventoryReconciliationService.ProcessPayload();
    }
}