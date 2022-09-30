using PurchaseOrderInformation.Domain;

namespace PurchaseOrderInformation.Pip3A13;

public interface IPipPayloadConverter<T>
{
    public T CreatePayloadFromRequest(string request);
}