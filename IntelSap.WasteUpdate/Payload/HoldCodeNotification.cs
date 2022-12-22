using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using ChemStarEmailHelper.Emails;
using IntelSap.WasteUpdate.DataAccessor;
using Microsoft.IdentityModel.Tokens;

namespace IntelSap.WasteUpdate.Payload;

public static class HoldCodeNotification
{
    public record InventoryInfo(string WarehouseCode, string Sku, string Lot, string UnitOfMeasure);

    /// <summary>
    /// Sends an inventory hold code update to the warehouses through email.
    /// </summary>
    public static bool SendEmail
    (
        IEmailController emailer,
        IEnumerable<WmsInventoryAccessor.WasteUpdateRequestAnd> wasteUpdated
    )
    {
        try
        {
            if (Configuration.WarehouseEmailAddresses.IsNullOrEmpty())
                throw new ChemStarTechnicalException("No recipient addresses specified.");
            if (Configuration.EmailOptions["DefaultFromAddress"].IsNullOrEmpty())
                throw new ChemStarTechnicalException("No sender address specified.");

            var email = new Email(
                Configuration.WarehouseEmailAddresses,
                Configuration.EmailOptions["DefaultFromAddress"]!,
                "Inventory Update",
                BuildEmailMessage(wasteUpdated));

            return emailer.TrySendEmail(email);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Inventory update email failed to send.", e);
        }
    }

    private static string BuildEmailMessage
    (
        IEnumerable<WmsInventoryAccessor.WasteUpdateRequestAnd> wasteUpdated
    ) =>
        // TODO: Eliminate these First() calls
        // TODO: Do the warehouses actually want to see the items as they appear in the WMS?
        "The following inventory has been identified as waste by the end user:" +
        wasteUpdated.Aggregate("", (message, item) =>
            message +
            $"\nWarehouse: {item.MatchingInventoryItems.First().WarehouseCode}" +
            $"/ SKU: {item.MatchingInventoryItems.First().Sku} " +
            $"/ Lot: {item.MatchingInventoryItems.First().Lot} " +
            $"/ Quantity: {item.MatchingWmsQuantity}" +
            $"/ UOM: {item.MatchingInventoryItems.First().UnitOfMeasure}");
}