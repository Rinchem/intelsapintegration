namespace IntelSapCommon.Outbound;

public interface IDataAccessor<T>
{
    ICollection<T> FetchData();
}