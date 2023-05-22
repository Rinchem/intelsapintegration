namespace IntelSap.PurchaseOrderInformation.Payload;

internal class ProductMappingOptions
{
    public string RinchemSupplierCode { get; set; }
    public string RinchemUom { get; set; }
    public decimal RinchemUomConversionFactor { get; set; }
}