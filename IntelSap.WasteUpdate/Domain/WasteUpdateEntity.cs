using ChemStarCommon.Exceptions;
using IntelSap.Common;
using IntelSap.WasteUpdate._4C1.Models;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace IntelSap.WasteUpdate.Domain;

public class WasteUpdateEntity
{
    public record WasteUpdateDatum(
        string Warehouse,
        string ProprietaryLotId,
        decimal ProductQuantity,
        string ProprietaryProductId
    );

    public List<WasteUpdateDatum> LineItems { get; }

    private WasteUpdateEntity(List<WasteUpdateDatum> lineItems) => LineItems = lineItems;

    public static WasteUpdateEntity Create(_4C1.Models.WasteUpdate payload)
    {
        Log.Debug("Mapping waste update data from Pip4C1.");
        var lineItems = VerifyLineItems(payload.InventoryReport.InventoryReportLineItem);
        return new WasteUpdateEntity(lineItems);
    }

    private static List<WasteUpdateDatum> VerifyLineItems
    (
        IReadOnlyCollection<InventoryReportLineItem> lineItems
    )
    {
        if (lineItems.IsNullOrEmpty())
            throw new ChemStarDataException("No line items sent specified Waste Update payload.");
        try
        {
            return lineItems.Select(i =>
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
                var numericQuantity = Convert.ToDecimal(quantityString);

                return new WasteUpdateDatum(warehouseAlias, lotId, numericQuantity, productId);
            }).ToList();
        }
        catch (Exception e) when (e is FormatException or OverflowException)
        {
            throw new ChemStarDataException(
                "A given ProductQuantity was not a valid decimal number.", e);
        }
        catch (Exception e)
        {
            throw new ChemStarException(
                "Something unexpected happened while verifying the data.", e);
        }
    }
}