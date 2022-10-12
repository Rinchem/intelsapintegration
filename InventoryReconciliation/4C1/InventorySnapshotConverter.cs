using ChemStarWmsDataHelper.Models;
using IntelSap.InventoryReconciliation.Domain;
using IntelSapCommon.Outbound;

namespace IntelSap.InventoryReconciliation._4C1;

public class InventorySnapshotConverter : ISnapshotConverter<WmsInventoryV1>
{
    public string ConvertToPayload(ICollection<WmsInventoryV1> inventorySnapshot) =>
        InventoryEntity
            .Create(inventorySnapshot)
            .ToList()
            .BuildPayload()
            .ToString();
}