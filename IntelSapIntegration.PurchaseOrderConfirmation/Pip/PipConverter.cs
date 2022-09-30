using System.Xml.Serialization;
using ChemStarWmsDataHelper.Models;
using IntelSapIntegration.PurchaseOrderConfirmation.Pip.Models._4B2;
using Serilog;

namespace IntelSapIntegration.PurchaseOrderConfirmation.Pip;

/// <summary>
/// Class used to convert a WMS Order object into a PIP object. (i.e. a 4b2)
/// </summary>
public class PipConverter
{
    private readonly List<WmsOrderV1> _wmsPurchaseOrders;

    public PipConverter(List<WmsOrderV1> wmsPurchaseOrders)
    {
        _wmsPurchaseOrders = wmsPurchaseOrders;
    }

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
    /// Cycle through each order and convert into a PIP object.
    /// </summary>
    /// <returns></returns>
    public List<ShipmentReceiptNotification> CreatePipsFromOrders()
    {
        Log.Debug($"Creating PIPs from orders. Total orders: {_wmsPurchaseOrders.Count}");

        List<ShipmentReceiptNotification> allThe4b2s = new();

        foreach (var order in _wmsPurchaseOrders)
        {
            var pipBuilder = new PipBuilder(order);
            var newlyBuiltPip = pipBuilder.Build();
            allThe4b2s.Add(newlyBuiltPip);
        }

        return allThe4b2s;
    }
}