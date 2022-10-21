using ChemStarCommon.Exceptions;
using IntelSap.WasteUpdate._4C1.Models;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace IntelSap.WasteUpdate.Domain;

public class WasteUpdateEntity
{
    public record WasteUpdateDatum(
        string ProprietaryLotId,
        decimal ProductQuantity,
        string ProprietaryProductId
    );

    public List<WasteUpdateDatum> LineItems { get; }

    public static WasteUpdateEntity Create(_4C1.Models.WasteUpdate payload)
    {
        Log.Debug("Mapping waste update data from Pip4C1.");
        var lineItems = VerifyLineItems(payload.InventoryReport.InventoryReportLineItem);
        return new WasteUpdateEntity(lineItems);
    }

    private WasteUpdateEntity(List<WasteUpdateDatum> lineItems) => LineItems = lineItems;

    private static List<WasteUpdateDatum> VerifyLineItems
    (
        List<InventoryReportLineItem> lineItems
    )
    {
        if (lineItems.IsNullOrEmpty())
            throw new ChemStarDataException("No line items sent specified Waste Update payload.");
        try
        {
            var verifiedLineItems = new List<WasteUpdateDatum>();

            foreach (var i in lineItems)
            {
                var lotId = i.InventoryProductQuantity.InventoryItemIdentification
                    .ProprietaryLotIdentifier;
                var quantityString = i.InventoryProductQuantity.ProductQuantity;
                var productId = i.ProductIdentification.PartnerProductIdentification
                    .ProprietaryProductIdentifier;

                var emptyFields = "";
                emptyFields += lotId.IsNullOrEmpty() ? " ProprietaryLotIdentifier" : "";
                emptyFields += quantityString.IsNullOrEmpty() ? " ProductQuantity" : "";
                emptyFields += productId.IsNullOrEmpty() ? " ProprietaryProductIdentifier" : "";
                if (!emptyFields.IsNullOrEmpty())
                    throw new ChemStarDataException("Null or empty fields:" + emptyFields);

                var numericQuantity = Convert.ToDecimal(quantityString);

                verifiedLineItems.Add(new WasteUpdateDatum(lotId, numericQuantity, productId));
            }

            return verifiedLineItems;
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