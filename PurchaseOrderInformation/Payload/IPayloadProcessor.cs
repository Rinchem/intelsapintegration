using PurchaseOrderInformation.Domain;

namespace PurchaseOrderInformation.Payload;

public interface IPayloadProcessor<T>
{
    public bool ProcessPayload(T payload);
}