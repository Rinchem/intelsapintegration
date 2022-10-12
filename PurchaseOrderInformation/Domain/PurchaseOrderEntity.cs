using IntelSap.PurchaseOrderInformation._3A13.Models;
using Serilog;

namespace IntelSap.PurchaseOrderInformation.Domain;

public class PurchaseOrderEntity
{
    public static PurchaseOrderEntity Create(PurchaseOrderInformationNotification payload)
    {
        Log.Debug("Mapping order data from Pip3A13.");
        // TODO: Map payload to PurchaseOrderInformation domain object
        return new PurchaseOrderEntity();
    }
}