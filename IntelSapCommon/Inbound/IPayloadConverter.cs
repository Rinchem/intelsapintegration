namespace IntelSapCommon.Inbound;

public interface IPayloadConverter<out T>
{
    public T ConvertToPayload(string request);
}