using ChemStarCommon.Exceptions;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common;
using LanguageExt;
using Serilog;

namespace IntelSap.InventoryReconciliation.Domain;

/* TODO - The class name here also seems quite a bit vague,
 * because inventoryEntity to me sounds like the Model, but that's actually
 * the InventoryRec.cs class. I think you mentioned you wanted this class
 * so you had a space to perform validation and whatnot, so maybe a better
 * alternative that would give more insight would be like ValidatedInventoryItem? 
 * Or ValidatedWmsItem? Not quite sure. Maybe Jason will have thoughts here.
 */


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

    public static IEnumerable<InventoryEntity> Create(IEnumerable<WmsInventoryV1> wmsInventory)
    {
        Log.Debug("Mapping inventory data from WMS Inventory snapshot.");
        return WrapInventorySnapshots(wmsInventory).Select(Create);
    }

    // TODO - I think this method and the one below, Create() both need some love in
    // in terms of general readability. There is not alot of content in either method
    // because of all the available shorthand but in using so much shorthand it really starts
    // to become quite messy looking. At minimum I think WrapInventorySnapshots could use a good
    // method header comment to help explain what is happening here. We want you in 6months from now,
    // or an entire new dev to be able to hop in on this method and very quickly know what's going on here.
    //
    // I'm typically not big fan of single char or shorthanded/abbreviated names (wmsI) because it can
    // just lead to a naming convention that becomes dev-specific (unless they're well known or able to very easily be understood.)
    // But in this case I think it passes since you can hover over the 'i' or 'wmsI' and know what that means
    // so to me that makes sense here.
    // 
    // Did want to point out that I like that you wrote inventorySnapshots here as opposed to the other spot
    // in a diff class where it was just snapshots and kind of vague. It helps to easily know what we're talking
    // about here w/o having to look around and remind myself what class or object I am in.
    private static IEnumerable<WrappedInventory> WrapInventorySnapshots
    (
        IEnumerable<WmsInventoryV1> wmsInventory
    ) =>
        wmsInventory
            .GroupBy(i => new { i.WarehouseCode, i.Sku, i.Lot, i.HoldCode })
            .Select(group => new WrappedInventory(
                GetFieldIfHomogenous(
                    group.Select(i => i.UnitOfMeasure).ToList(), "UnitOfMeasure"),
                group.Key.WarehouseCode,
                group.Key.Sku,
                group.Key.HoldCode ?? "",
                group.Key.Lot,
                group.Sum(wmsI => wmsI.Quantity),
                GetFieldIfHomogenous(
                    group.Select(i => i.EndUserPartNumber).ToList(), "EndUserPartNumber"))
            );

    // TODO - Some notes related from my comment above. But I def think this method
    // suffers from using shorthand at cost of readability again. Possible aid to this here
    // would be set some of these tables to vars outside the object creation like you did with productAlias
    // i.e. warehousealias, holdCode etc.
    // Another possibly aid would be using the named arguments here. 
    //
    // The latter half of the arguments are fairly clear, lot goes to lot, quantity to quantity etc.
    // But I am a bit lost in all the commas and new lines going on in the beginning.
    //
    private static InventoryEntity Create(WrappedInventory inventoryItem)
    {
        var productAlias = Configuration.ProductAliasTable.GetAliasObjectOrException(inventoryItem.Sku);
        return new InventoryEntity(
            productAlias.IntelUom,
            (
                new AliasTable(Configuration.WarehouseAliases)
                    .GetAliasValueOrRawValue(inventoryItem.WarehouseCode)!,
                productAlias.StorageLocation
            ),
            new AliasTable(Configuration.HoldCodeAliases)
                .GetAliasValueOrRawValue(inventoryItem.HoldCode)!,
            "Project",
            inventoryItem.Lot,
            inventoryItem.Quantity * productAlias.IntelUomConversionFactor,
            inventoryItem.EndUserPartNumber,
            "Project");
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