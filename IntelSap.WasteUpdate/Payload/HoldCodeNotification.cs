using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using ChemStarEmailHelper.Emails;
using Microsoft.IdentityModel.Tokens;
using static IntelSap.WasteUpdate.DataAccessor.WmsInventoryAccessor;

namespace IntelSap.WasteUpdate.Payload;

public static class HoldCodeNotification
{
    public record InventoryInfo(string WarehouseCode, string Sku, string Lot, string UnitOfMeasure);

    /// <summary>
    /// Sends an inventory hold code update to the warehouses through email.
    /// </summary>
    public static bool SendHoldCodeUpdateEmail
    (
        this IEmailController emailer,
        IEnumerable<WasteUpdateRequestAndMatchingInventory> wasteUpdated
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
        IEnumerable<WasteUpdateRequestAndMatchingInventory> wasteUpdated
    ) =>
        // TODO: Eliminate these First() calls
        "The following inventory has been identified as waste by the end user:" +
        wasteUpdated.Aggregate("", (message, item) =>
            message +
            $"\nWarehouse: {item.MatchingInventoryItems.First().WarehouseCode}" +
            $"/ SKU: {item.MatchingInventoryItems.First().Sku} " +
            $"/ Lot: {item.MatchingInventoryItems.First().Lot} " +
            $"/ Quantity: {item.MatchingWmsQuantity}" +
            $"/ UOM: {item.MatchingInventoryItems.First().UnitOfMeasure}");
}