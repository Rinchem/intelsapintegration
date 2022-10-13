using System.Xml.Serialization;
using IntelSap.WasteUpdate._4C1.Models;

namespace _3B12R.TestSender._4C1Scrap;

public class Pip4C1PayloadConverter
{
    /// <summary>
    /// Convert PIP object into string in order to attach to RnifSender.ServiceContent.
    /// </summary>
    public static string ConvertPipToString(WasteUpdate wasteUpdate)
    {
        // Create an instance of the XmlSerializer, to serialize the object into a string.
        var serializer = new XmlSerializer(typeof(WasteUpdate));
        using StringWriter textWriter = new();
        // Serialize and load textWriter with data.
        serializer.Serialize(textWriter, wasteUpdate);

        return textWriter.ToString();
    }
}