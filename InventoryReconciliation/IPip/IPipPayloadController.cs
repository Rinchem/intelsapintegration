namespace InventoryReconciliation.IPip;

public interface IPipPayloadController<T>
{
    string CreatePayloadFromSnapshot(ICollection<T> snapshot);
}