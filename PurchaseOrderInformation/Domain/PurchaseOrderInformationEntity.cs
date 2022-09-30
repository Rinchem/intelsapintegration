using PurchaseOrderInformation.Pip3A13;

namespace PurchaseOrderInformation.Domain;

public class PurchaseOrderInformationEntity
{
    public static PurchaseOrderInformationEntity Create(Pip3A13Payload payload)
    {
        // TODO: Map payload to PurchaseOrderInformation domain object
        return new PurchaseOrderInformationEntity();
    }
}
