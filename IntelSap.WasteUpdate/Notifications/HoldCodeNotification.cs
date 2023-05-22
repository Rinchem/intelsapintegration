using ChemStarCommon.Exceptions;
using ChemStarEmailHelper;
using ChemStarEmailHelper.Emails;
using ChemStarWmsDataHelper.Models;
using Microsoft.IdentityModel.Tokens;

namespace IntelSap.WasteUpdate.Notifications;

public static class HoldCodeNotification
{
    /// <summary>
    /// Sends an inventory hold code update to the warehouses through email.
    /// </summary>
    public static void SendHoldCodeUpdateEmail
    (
        this IEmailController emailer,
        IEnumerable<WmsInventoryV1> wasteUpdated
    )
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

        emailer.SendEmail(email);
    }

    private static string BuildEmailMessage(IEnumerable<WmsInventoryV1> wasteUpdated) =>
        "The following inventory has been identified as waste by the end user:" +
        wasteUpdated.Aggregate("", (message, item) =>
            message +
            $"\nWarehouse: {item.WarehouseCode}" +
            $"/ SKU: {item.Sku} " +
            $"/ Lot: {item.Lot} " +
            $"/ Quantity: {item.Quantity}" +
            $"/ UOM: {item.UnitOfMeasure}");
}