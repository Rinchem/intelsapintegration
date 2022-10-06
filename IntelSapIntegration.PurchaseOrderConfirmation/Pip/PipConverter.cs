using ChemStarCommon.Exceptions;
using ChemStarWmsDataHelper.Models;
using IntelSapIntegration.PurchaseOrderConfirmation.Pip.Models._4B2;
using System.Xml.Serialization;

namespace IntelSapIntegration.PurchaseOrderConfirmation.Pip;

/// <summary>
/// Class used to convert a WMS Order object into a PIP object. (i.e. a 4b2)
/// </summary>
public class PipConverter
{
    /// <summary>
    /// Convert PIP object into string in order to attach to RnifSender.ServiceContent.
    /// </summary>
    public static string ConvertPipToString(ShipmentReceiptNotification shipmentNotification)
    {
        // Create an instance of the XmlSerializer, to serialize the object into a string.
        var serializer = new XmlSerializer(typeof(ShipmentReceiptNotification));
        using StringWriter textWriter = new();
        // Serialize and load textWriter with data.
        serializer.Serialize(textWriter, shipmentNotification);

        return textWriter.ToString();
    }

    /// <summary>
    /// Convert order into a PIP object.
    /// </summary>
    /// <returns>A 4B2 Shipment Receipt Notifications</returns>
    public static ShipmentReceiptNotification CreatePipFromOrder(WmsOrderV1 inboundOrder)
    {
        try
        {
            return PipBuilder.Build(inboundOrder);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to create 4B2 PIP.", e);
        }
    }
}