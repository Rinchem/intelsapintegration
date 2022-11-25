namespace IntelSap.Common.Inbound;

public interface IPayloadConverter<out T>
{
    /// <summary>
    /// Converts a payload from a received pip from string format to a
    /// local data structure to be used in processing.
    /// </summary>
    /// <param name="request">payload data from a pip.</param>
    /// <returns>The payload data transposed as another data structure.</returns>
    public T ConvertToPayload(string request);
}