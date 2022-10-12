namespace IntelSapCommon.Outbound;

public interface ISnapshotConverter<T>
{
    string ConvertToPayload(ICollection<T> snapshot);
}