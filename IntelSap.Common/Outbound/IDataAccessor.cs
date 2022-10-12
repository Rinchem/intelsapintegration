namespace IntelSap.Common.Outbound;

public interface IDataAccessor<T>
{
    ICollection<T> FetchData();
}