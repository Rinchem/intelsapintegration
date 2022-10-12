using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace IntelSap.InventoryReconciliation._4C1;

internal static class Pip4C1PayloadStringWriter
{
    private static readonly XmlWriterSettings XmlWriterSettings = new() {Encoding = Encoding.UTF8,};

    public static string ToStringFromPayload(this Models.InventoryReconciliation inventory)
    {
        var serializer = new XmlSerializer(typeof(Models.InventoryReconciliation));
        var w = new Utf8StringWriter();
        using (var xw = XmlWriter.Create(w, XmlWriterSettings)) serializer.Serialize(xw, inventory);
        return w.ToString();
    }

    private class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }
}