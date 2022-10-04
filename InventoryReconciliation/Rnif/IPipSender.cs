namespace InventoryReconciliation.Rnif;

public interface IPipSender<out T>
{
    public T Build(string content);

    public string Send();
}