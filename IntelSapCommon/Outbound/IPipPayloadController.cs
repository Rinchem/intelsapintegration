namespace IntelSapCommon.Outbound;

public interface IPipPayloadController<T>
{
    string CreatePayloadFromSnapshot(ICollection<T> snapshot);
}