using System.Xml.Serialization;

namespace _3B12R.TestSender._3A13.Pip3A13;

public class Pip3A13PayloadConverter
{
    /// <summary>
    /// Convert PIP object into string in order to attach to RnifSender.ServiceContent.
    /// </summary>
    public static string ConvertPipToString(Pip3A13Payload purchaseOrder)
    {
        // Create an instance of the XmlSerializer, to serialize the object into a string.
        var serializer = new XmlSerializer(typeof(Pip3A13Payload));
        using StringWriter textWriter = new();
        // Serialize and load textWriter with data.
        serializer.Serialize(textWriter, purchaseOrder);

        return textWriter.ToString();
    }
}