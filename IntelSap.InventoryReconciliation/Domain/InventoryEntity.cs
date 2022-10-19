using ChemStarWmsDataHelper.Models;
using Serilog;

namespace IntelSap.InventoryReconciliation.Domain;

internal class InventoryEntity
{
    public string GlobalProductionUnitOfMeasureCode { get; }
    public (string Plant, string StorageLocation) ProprietaryBusinessIdentifier { get; }
    public string GlobalInventoryCode { get; }
    public string ProprietarySerialIdentifier { get; }
    public string ProprietaryLotIdentifier { get; }
    public decimal ProductQuantity { get; }
    public string ProprietaryProductIdentifier { get; }
    public string RevisionIdentifier { get; }

    public static IEnumerable<InventoryEntity> Create(IEnumerable<WmsInventoryV1> wmsInventory)
    {
        Log.Debug($"Mapping inventory data from WMS Inventory snapshot.");
        // TODO: Wrap transactions by Sku/Lot#/HoldCode? (Effects Quantity)
        return wmsInventory.Select(Create);
    }

    private static InventoryEntity Create(WmsInventoryV1 inventoryItem)
    {
        return new InventoryEntity(
            inventoryItem.UnitOfMeasure,
            inventoryItem.Lot,
            inventoryItem.Quantity,
            inventoryItem.EndUserPartNumber ?? "" // TODO: Find default value
        );
    }

    private InventoryEntity
    (
        string unitOfMeasure,
        string lot,
        decimal quantity,
        string endUserPartNumber
    )
    {
        GlobalProductionUnitOfMeasureCode = unitOfMeasure;
        ProprietaryBusinessIdentifier =
            ("", ""); // TODO: Alias From WarehouseCode (Attributes) or RM01 / EM01"
        GlobalInventoryCode =
            ""; /* TODO: Alias from WmsInventory.HoldCode (QA could come from Attributes)
                 * Blank/Ok = "Available", OH = "On Hold", QA = "Quality Assurance" */
        ProprietarySerialIdentifier =
            ""; // TODO: Hard coded to "Project" or "Consignment" OR from Attributes
        ProprietaryLotIdentifier = lot;
        ProductQuantity = quantity;
        ProprietaryProductIdentifier = endUserPartNumber;
        RevisionIdentifier =
            ""; /* TODO: From specs file: 'Special stock indicator e.g. "Consignment",
                 * (Source from Item category 3A13)'
                 * INC Attribute? */
    }
}