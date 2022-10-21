using ChemStarCommon.Exceptions;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common;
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
        var proprietaryBusinessIdentifier =
        (
            AliasMapping.CheckTable(inventoryItem.WarehouseCode,
                Configuration.WarehouseAliases, true, "RM01")!,
            AliasMapping.CheckTable(inventoryItem.WarehouseCode,
                Configuration.WarehouseAliases, true, "EM01")!
        );

        var globalInventoryCode = // TODO: HoldCode
            AliasMapping.CheckTable("", Configuration.HoldCodeAliases, false)
            ?? throw new ChemStarTechnicalException("Invalid GlobalInventoryCode.");

        return new InventoryEntity(
            inventoryItem.UnitOfMeasure,
            proprietaryBusinessIdentifier,
            globalInventoryCode,
            "Project", // TODO: SerialId
            inventoryItem.Lot,
            inventoryItem.Quantity,
            inventoryItem.EndUserPartNumber ?? throw new ChemStarTechnicalException(
                "EndUserPartNumber is null."),
            "Project" // TODO: RevisionId
        );
    }

    private InventoryEntity
    (
        string unitOfMeasure,
        (string, string) businessId,
        string globalInventoryCode,
        string serialId,
        string lot,
        decimal quantity,
        string endUserPartNumber,
        string revisionId
    )
    {
        GlobalProductionUnitOfMeasureCode = unitOfMeasure;
        ProprietaryBusinessIdentifier = businessId;
        GlobalInventoryCode = globalInventoryCode;
        ProprietarySerialIdentifier = serialId;
        ProprietaryLotIdentifier = lot;
        ProductQuantity = quantity;
        ProprietaryProductIdentifier = endUserPartNumber;
        RevisionIdentifier = revisionId;
    }
}