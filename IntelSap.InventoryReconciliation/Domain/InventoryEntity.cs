using ChemStarCommon.Exceptions;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common;
using LanguageExt;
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

    private record WrappedInventory(
        string UnitOfMeasure,
        string WarehouseCode,
        string Sku,
        string HoldCode,
        string Lot,
        decimal Quantity,
        string EndUserPartNumber
    );

    /// <summary>
    /// Creates <c>InventoryEntities</c> transposed from the given WMS data.
    /// </summary>
    /// <param name="wmsInventory">data from a snapshot of inventory data from the WMS.</param>
    /// <returns>A group of <c>InventoryEntity</c> objects from the <c>wmsInventory</c>.</returns>
    public static IEnumerable<InventoryEntity> Create(IEnumerable<WmsInventoryV1> wmsInventory)
    {
        Log.Debug("Mapping inventory data from WMS Inventory snapshot.");
        return WrapInventorySnapshots(wmsInventory).Select(Create);
    }

    private static IEnumerable<WrappedInventory> WrapInventorySnapshots
    (
        IEnumerable<WmsInventoryV1> wmsInventory
    ) =>
        wmsInventory
            .GroupBy(i => new {i.WarehouseCode, i.Sku, i.Lot, i.HoldCode})
            .Select(group => new WrappedInventory(
                GetFieldIfHomogenous(
                    group.Select(i => i.UnitOfMeasure).ToList(), "UnitOfMeasure"),
                group.Key.WarehouseCode,
                group.Key.Sku,
                group.Key.HoldCode ?? "",
                group.Key.Lot,
                group.Sum(wmsItem => wmsItem.Quantity),
                GetFieldIfHomogenous(
                    group.Select(i => i.EndUserPartNumber).ToList(), "EndUserPartNumber")));

    private static InventoryEntity Create(WrappedInventory inventoryItem)
    {
        var productAlias = Configuration.ProductAliasTable
            .GetAliasObjectOrException(inventoryItem.Sku);
        var warehouse = new AliasTable(Configuration.WarehouseAliases)
            .GetAliasValueOrRawValue(inventoryItem.WarehouseCode)!;
        var holdCode = new AliasTable(Configuration.HoldCodeAliases)
            .GetAliasValueOrRawValue(inventoryItem.HoldCode)!;

        return new InventoryEntity(
            productAlias.IntelUom,
            (warehouse, productAlias.StorageLocation),
            holdCode,
            "Standard",
            inventoryItem.Lot,
            inventoryItem.Quantity * productAlias.IntelUomConversionFactor,
            inventoryItem.EndUserPartNumber,
            "Standard");
    }

    private static string GetFieldIfHomogenous(IReadOnlyCollection<string?> fields, string title)
    {
        if (fields.Any(f => f.IsNull()))
            throw new ChemStarTechnicalException($"Null field present in WMS for {title}");
        return (fields.All(f => f == fields.First())
            ? fields.First()
            : throw new ChemStarTechnicalException($"Mismatched values in WMS for {title}."))!;
    }
}