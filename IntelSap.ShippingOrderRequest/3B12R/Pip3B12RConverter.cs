using System.Xml.Serialization;
using ChemStarCommon.Exceptions;
using Serilog;

namespace IntelSap.ShippingOrderRequest._3B12R;

public class Pip3B12RConverter
{
    /// <summary>
    /// Deserialize the service context of RNIF message into 3B12R.
    /// </summary>
    public static Models.ShippingOrderRequest DeserializeIntoPip(string serviceContent)
    {
        try
        {
            Log.Debug("Deserializing request into 3B12R.");

            // Create an instance of the XmlSerializer.
            var serializer = new XmlSerializer(typeof(Models.ShippingOrderRequest));
            // Read the request content as stream.
            using var reader = new StringReader(serviceContent);
            // Call the Deserialize method to restore the object's state.
            var orderRequest = (Models.ShippingOrderRequest?)serializer.Deserialize(reader);

            return orderRequest ??
                   throw new ChemStarTechnicalException("Failed to deserialize into 3B12R. ShippingOrderRequest is null.");
        }
        catch (ChemStarTechnicalException)
        {
            throw;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to deserialize into 3B12R.", e);
        }
    }
}