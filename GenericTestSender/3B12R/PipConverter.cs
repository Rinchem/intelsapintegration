using IntelSap.ShippingOrderRequest._3B12R.Models;
using System.Xml.Serialization;

namespace _3B12R.TestSender._3B12R;

/// <summary>
/// Class used to convert a WMS Order object into a PIP object. (i.e. a 3B2)
/// </summary>
public class PipConverter
{
    /// <summary>
    /// Convert PIP object into string in order to attach to RnifSender.ServiceContent.
    /// </summary>
    public static string ConvertPipToString(ShippingOrderRequest orderRequest)
    {
        // Create an instance of the XmlSerializer, to serialize the object into a string.
        var serializer = new XmlSerializer(typeof(ShippingOrderRequest));
        using StringWriter textWriter = new();
        // Serialize and load textWriter with data.
        serializer.Serialize(textWriter, orderRequest);

        return textWriter.ToString();
    }
}