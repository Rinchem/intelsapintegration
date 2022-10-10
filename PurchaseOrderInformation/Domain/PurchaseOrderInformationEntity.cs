using PurchaseOrderInformation.Pip3A13;
using Serilog;

namespace PurchaseOrderInformation.Domain;

public class PurchaseOrderInformationEntity
{
    public static PurchaseOrderInformationEntity Create(Pip3A13Payload payload)
    {
        Log.Debug("Mapping order data from Pip3A13.");
        // TODO: Map payload to PurchaseOrderInformation domain object
        return new PurchaseOrderInformationEntity();
    }
}