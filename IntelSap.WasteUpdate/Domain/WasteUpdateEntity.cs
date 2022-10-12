using WasteUpdate.Pip4C1;

namespace WasteUpdate.Domain;

public class WasteUpdateEntity
{
    public static WasteUpdateEntity Create(Pip4C1Payload payload)
    {
        // TODO: Map payload to PurchaseOrderInformation domain object
        return new WasteUpdateEntity();
    }
}