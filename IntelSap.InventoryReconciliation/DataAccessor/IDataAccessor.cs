namespace InventoryReconciliation.DataAccessor;

public interface IDataAccessor<T>
{
    ICollection<T> FetchData();
}