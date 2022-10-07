namespace IntelSapCommon.Outbound;

public interface IPipSender<out T>
{
    public T Build(string content);

    public string Send();
}