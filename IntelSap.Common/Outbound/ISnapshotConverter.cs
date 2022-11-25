namespace IntelSap.Common.Outbound;

public interface ISnapshotConverter<T>
{
    /// <summary>
    /// Converts a snapshot of data to a format that can be used to build a pip payload.
    /// </summary>
    /// <param name="snapshot">snapshot of data for use in a pip payload.</param>
    /// <returns>The snapshot data transposed as another data structure.</returns>
    string ConvertToPayload(ICollection<T> snapshot);
}