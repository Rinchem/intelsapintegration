using ChemStarWmsDataHelper.Models;
using InventoryReconciliation.Domain;
using InventoryReconciliation.IPip;
using Serilog;

namespace InventoryReconciliation.Pip4C1;

public class Pip4C1PayloadController : IPipPayloadController<WmsInventoryV1>
{
    public string CreatePayloadFromSnapshot(ICollection<WmsInventoryV1> inventorySnapshot)
    {
        Log.Debug($"Creating PIPs from {inventorySnapshot.Count} inventories.");
        return InventoryEntity
            .Create(inventorySnapshot)
            .ToList()
            .BuildPayload()
            .ToString();
    }
}