namespace IntelSap.Common.Inbound;

public interface IPayloadConverter<out T>
{
    public T ConvertToPayload(string request);
}