namespace IntelSap.Common.Outbound;

public interface ISender<out T>
{
    public T Build(string content);

    public string Send();
}