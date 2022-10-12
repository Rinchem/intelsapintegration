namespace IntelSap.Common.Inbound;

public interface IPayloadProcessor<in T>
{
    public bool ProcessPayload(T payload);
}