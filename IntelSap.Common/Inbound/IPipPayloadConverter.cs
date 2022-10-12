namespace IntelSap.Common.Inbound;

public interface IPipPayloadConverter<out T>
{
    public T CreatePayloadFromRequest(string request);
}