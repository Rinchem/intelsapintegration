namespace IntelSap.Common.Inbound;

public interface IPayloadProcessor<in T>
{
    /// <summary>
    /// Utilizes received pip payload data in processing.
    /// </summary>
    /// <param name="payload">payload data in the form of a local data structure.</param>
    /// <returns><c>true</c> if the processing succeeded, <c>false</c> otherwise.</returns>
    public string ProcessPayload(T payload);
}