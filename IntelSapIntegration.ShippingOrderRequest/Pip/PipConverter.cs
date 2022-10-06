using System.Xml.Serialization;
using ChemStarCommon.Exceptions;
using Serilog;

namespace IntelSapIntegration.ShippingOrderRequest.Pip;

public class PipConverter
{
    /// <summary>
    /// Deserialize the service context of RNIF message into 3B12R.
    /// </summary>
    public static Models._3B12R.ShippingOrderRequest DeserializeIntoPip(string serviceContent)
    {
        try
        {
            Log.Debug("Deserializing request into 3B12R.");

            // Create an instance of the XmlSerializer.
            var serializer = new XmlSerializer(typeof(Models._3B12R.ShippingOrderRequest));
            // Read the request content as stream.
            using var reader = new StringReader(serviceContent);
            // Call the Deserialize method to restore the object's state.
            var orderRequest = (Models._3B12R.ShippingOrderRequest?)serializer.Deserialize(reader);

            return orderRequest ??
                   throw new ChemStarTechnicalException("Failed to deserialize into 3B12R. Orderrequest was null.");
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