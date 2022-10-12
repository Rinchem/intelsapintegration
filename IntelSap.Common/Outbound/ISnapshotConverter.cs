namespace IntelSap.Common.Outbound;

public interface ISnapshotConverter<T>
{
    string ConvertToPayload(ICollection<T> snapshot);
}