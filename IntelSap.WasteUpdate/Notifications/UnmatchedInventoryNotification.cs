using ChemStarEmailHelper;
using static IntelSap.WasteUpdate.DataAccessor.WmsInventoryAccessor;

namespace IntelSap.WasteUpdate.Notifications;

public static class UnmatchedInventoryNotification
{
    public static void SendUnmatchedInventoryEmail
    (
        this IEmailController emailer,
        IEnumerable<WasteUpdateRequestAndMatchingInventory> unmatchedInventory
    ) =>
        emailer.SendDataSupportEmail(
            "No matching inventory data in WMS (Lot / ProductId):" +
            unmatchedInventory.Aggregate("", (message, empty) =>
                message +
                $"\n{empty.RequestWasteItem.ProprietaryLotId} " +
                $"/ {empty.RequestWasteItem.ProprietaryProductId}"));
}