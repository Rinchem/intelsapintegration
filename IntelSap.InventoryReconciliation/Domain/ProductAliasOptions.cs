namespace IntelSap.InventoryReconciliation.Domain;

internal class ProductAliasOptions
{
    public string StorageLocation { get; set; }
    public string IntelUom { get; set; }
    public decimal IntelUomConversionFactor { get; set; }
}