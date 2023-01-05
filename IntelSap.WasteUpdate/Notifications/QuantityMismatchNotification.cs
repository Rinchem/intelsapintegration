using ChemStarEmailHelper;
using static IntelSap.WasteUpdate.DataAccessor.WmsInventoryAccessor;

namespace IntelSap.WasteUpdate.Notifications;

public static class QuantityMismatchNotification
{
    public static void SendQuantityMismatchEmail
    (
        this IEmailController emailer,
        IEnumerable<WasteUpdateRequestAndMatchingInventory> requestedInventory
    )
    {
        var mismatchedQuantityItems = requestedInventory
            .Filter(i => i.RequestQuantity != i.MatchingWmsQuantity)
            .ToList();
        if (!mismatchedQuantityItems.Any()) return;

        var message =
            "The requested quantity for the following items did not match our data:\n" +
            "([Lot / ProductId]: Requested Quantity | Actual Quantity)" +
            mismatchedQuantityItems.Aggregate("", (message, item) =>
                message +
                $"\n[{item.RequestWasteItem.ProprietaryLotId} " +
                $"/ {item.RequestWasteItem.ProprietaryProductId}]: " +
                $"{item.RequestQuantity} | {item.MatchingWmsQuantity}");
        emailer.SendDataSupportEmail(message);
    }
}