namespace IntelSap.Common.Inbound;

public interface IPayloadProcessor<in T>
{
    /// <summary>
    /// Utilizes received pip payload data in processing.
    /// </summary>
    /// <param name="payload">payload data in the form of a local data structure.</param>
    public void ProcessPayload(T payload);
}