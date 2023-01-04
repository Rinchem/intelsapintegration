using ChemStarCommon.Exceptions;
using IntelSap.Common;
using IntelSap.WasteUpdate._4C1.Models;
using Microsoft.IdentityModel.Tokens;

namespace IntelSap.WasteUpdate.Domain;

public record WasteUpdateDatum
{
    public string Warehouse { get; }
    public string ProprietaryLotId { get; }
    public decimal ProductQuantity { get; }
    public string ProprietaryProductId { get; }

    public WasteUpdateDatum(InventoryReportLineItem i)
    {
        var warehouse = i
            .InventoryOwner
            .BusinessDescription
            .PartnerBusinessIdentification
            .ProprietaryBusinessIdentifier;
        var lotId = i
            .InventoryProductQuantity
            .InventoryItemIdentification
            .ProprietaryLotIdentifier;
        var quantityString = i
            .InventoryProductQuantity
            .ProductQuantity;
        var productId = i
            .ProductIdentification
            .PartnerProductIdentification
            .ProprietaryProductIdentifier;

        var emptyFields = "";
        emptyFields += warehouse.IsNullOrEmpty() ? " Warehouse" : "";
        emptyFields += lotId.IsNullOrEmpty() ? " ProprietaryLotIdentifier" : "";
        emptyFields += quantityString.IsNullOrEmpty() ? " ProductQuantity" : "";
        emptyFields += productId.IsNullOrEmpty() ? " ProprietaryProductIdentifier" : "";
        if (!emptyFields.IsNullOrEmpty())
            throw new ChemStarDataException("Null or empty fields:" + emptyFields);

        var warehouseAlias =
            new AliasTable(Configuration.WarehouseAliases).GetAliasValueOrNull(warehouse)
            ?? throw new ChemStarDataException(
                "Unexpected value given for inventory warehouse: " + warehouse);

        decimal numericQuantity;
        try
        {
            numericQuantity = Convert.ToDecimal(quantityString);
        }
        catch (Exception e)
        {
            throw new ChemStarDataException(
                $"Unexpected value given for quantity: {quantityString}", e);
        }

        Warehouse = warehouseAlias;
        ProprietaryLotId = lotId;
        ProductQuantity = numericQuantity;
        ProprietaryProductId = productId;
    }
}