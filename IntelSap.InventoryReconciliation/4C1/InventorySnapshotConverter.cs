using ChemStarWmsDataHelper.Models;
using IntelSap.Common.Outbound;
using IntelSap.InventoryReconciliation.Domain;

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