using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using ChemStarEmailHelper.Emails;
using ChemStarWmsDataHelper.Models;
using Microsoft.IdentityModel.Tokens;

namespace IntelSap.WasteUpdate.Payload;

public static class HoldCodeNotification
{
    /// <summary>
    /// Sends an inventory hold code update to the warehouses through email.
    /// </summary>
    public static bool SendEmail
    (
        IEmailController emailer,
        IEnumerable<List<WmsInventoryV1>> wasteUpdated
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

    private static string BuildEmailMessage(IEnumerable<List<WmsInventoryV1>> wasteUpdated) =>
        "The following inventory has been identified as waste by the end user:" +
        wasteUpdated.Aggregate("", (message, item) =>
            message +
            $"\nWarehouse: {item.First().WarehouseCode}" +
            $"/ SKU: {item.First().Sku} " +
            $"/ Lot: {item.First().Lot} " +
            $"/ Quantity: {item.Sum(i => i.Quantity)} {item.First().UnitOfMeasure}");
}