using ChemStarCommon.Exceptions;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common;
using LanguageExt;
using Microsoft.IdentityModel.Tokens;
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
        string HoldCode,
        string Lot,
        decimal Quantity,
        string EndUserPartNumber
    );

    public static IEnumerable<InventoryEntity> Create(IEnumerable<WmsInventoryV1> wmsInventory)
    {
        Log.Debug("Mapping inventory data from WMS Inventory snapshot.");
        return WrapInventorySnapshots(wmsInventory).Select(Create);
    }

    private static IEnumerable<WrappedInventory> WrapInventorySnapshots
    (
        IEnumerable<WmsInventoryV1> wmsInventory
    )
    {
        var wrappedInventory = wmsInventory
            .GroupBy(i => new {i.WarehouseCode, i.Sku, i.Lot, i.HoldCode})
            .Select(group =>
                new WrappedInventory(
                    GetFieldIfHomogenous(
                        group.Select(i => i.UnitOfMeasure).ToList(),
                        "UnitOfMeasure"),
                    group.Key.WarehouseCode,
                    group.Key.HoldCode ?? "",
                    group.Key.Lot,
                    group.Sum(wmsI => wmsI.Quantity),
                    GetFieldIfHomogenous(
                        group.Select(i => i.EndUserPartNumber).ToList(),
                        "EndUserPartNumber")
                )
            );
        return wrappedInventory;
    }

    private static InventoryEntity Create(WrappedInventory inventoryItem)
    {
        var proprietaryBusinessIdentifier =
        (
            AliasMapping.CheckTable(inventoryItem.WarehouseCode,
                Configuration.WarehouseAliases, true, "RM01")!,
            AliasMapping.CheckTable(inventoryItem.WarehouseCode,
                Configuration.WarehouseAliases, true, "EM01")!
        );

        var globalInventoryCode =
            AliasMapping.CheckTable(inventoryItem.HoldCode, Configuration.HoldCodeAliases, false)
            ?? throw new ChemStarTechnicalException("Invalid GlobalInventoryCode.");

        return new InventoryEntity(
            inventoryItem.UnitOfMeasure,
            proprietaryBusinessIdentifier,
            globalInventoryCode,
            "Project", // TODO: SerialId
            inventoryItem.Lot,
            inventoryItem.Quantity,
            inventoryItem.EndUserPartNumber,
            "Project" // TODO: RevisionId
        );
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