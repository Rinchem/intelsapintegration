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

                if (lotId.IsNullOrEmpty())
                    throw new ChemStarDataException("Null or empty ProprietaryLotIdentifier.");
                if (quantityString.IsNullOrEmpty())
                    throw new ChemStarDataException("Null or empty ProductQuantity.");
                if (productId.IsNullOrEmpty())
                    throw new ChemStarDataException("Null or empty ProprietaryProductIdentifier.");

                var numericQuantity = Convert.ToDecimal(quantityString);

                verifiedLineItems.Add(new WasteUpdateDatum(lotId, numericQuantity, productId));
            }

            return verifiedLineItems;
        }
        catch (FormatException e)
        {
            throw new ChemStarDataException(
                "There is a formatting issue in the received data. " +
                "(This is likely due to the ProductQuantity).", e);
        }
        catch (Exception e)
        {
            throw new ChemStarException(
                "Something unexpected happened while verifying the data.", e);
        }
    }
}