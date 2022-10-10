using Serilog;
using WasteUpdate.Pip4C1;

namespace WasteUpdate.Domain;

public class WasteUpdateEntity
{
    public static WasteUpdateEntity Create(Pip4C1Payload payload)
    {
        Log.Debug("Mapping waste update data from Pip4C1.");
        // TODO: Map payload to PurchaseOrderInformation domain object
        return new WasteUpdateEntity();
    }
}