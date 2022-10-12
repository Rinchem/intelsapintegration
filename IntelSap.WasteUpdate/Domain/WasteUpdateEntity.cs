using Serilog;

namespace IntelSap.WasteUpdate.Domain;

public class WasteUpdateEntity
{
    public static WasteUpdateEntity Create(_4C1.Models.WasteUpdate payload)
    {
        Log.Debug("Mapping waste update data from Pip4C1.");
        // TODO: Map payload to PurchaseOrderInformation domain object
        return new WasteUpdateEntity();
    }
}