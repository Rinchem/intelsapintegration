using System.Text;
using System.Xml.Serialization;
using ChemStarCommon.Exceptions;
using ChemStarWmsDataHelper.Models;

namespace IntelSap.AdvanceShipmentNotification._3B2;

/// <summary>
/// Class used to convert a WMS Order object into a PIP object. (i.e. a 3B2)
/// </summary>
public static class Pip3B2Converter
{
    /// <summary>
    /// Convert PIP object into string in order to attach to RnifSender.ServiceContent.
    /// </summary>
    public static string ConvertPipToString(Models.AdvanceShipmentNotification shipmentNotification)
    {
        // Create an instance of the XmlSerializer, to serialize the object into a string.
        var serializer = new XmlSerializer(typeof(Models.AdvanceShipmentNotification));
        using Utf8StringWriter textWriter = new();

        // Serialize and load textWriter with data.
        serializer.Serialize(textWriter, shipmentNotification);

        return textWriter.ToString();
    }

    /// <summary>
    ///     Convert order into a PIP object.
    /// </summary>
    /// <returns>A list of 3B2 Advance Shipment Notifications</returns>
    public static Models.AdvanceShipmentNotification CreatePipFromOrder(WmsOrderV1 inboundOrder)
    {
        try
        {
            return Pip3B2Builder.Build(inboundOrder);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to create 3B2 PIP.", e);
        }
    }
}

public sealed class Utf8StringWriter : StringWriter
{
    public override Encoding Encoding => Encoding.UTF8;
}