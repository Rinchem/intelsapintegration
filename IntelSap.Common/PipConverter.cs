using System.Xml.Serialization;
using ChemStarCommon.Exceptions;
using Serilog;

namespace IntelSap.Common;

public class PipConverter
{
    public static T DeserializeIntoPip<T>(string serviceContent)
    {
        try
        {
            Log.Debug($"Deserializing request into {typeof(T).Name}.");

            // Create an instance of the XmlSerializer.
            var serializer = new XmlSerializer(typeof(T));
            // Read the request content as stream.
            using var reader = new StringReader(serviceContent);
            // Call the Deserialize method to restore the object's state.
            var orderRequest = (T?)serializer.Deserialize(reader);

            return orderRequest ??
                   throw new ChemStarTechnicalException(
                       $"Failed to deserialize into {typeof(T).Name}. Value is null.");
        }
        catch (ChemStarTechnicalException)
        {
            throw;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException($"Failed to deserialize into {typeof(T).Name}.", e);
        }
    }

    /// <summary>
    /// Convert PIP object into string in order to attach to RnifSender.ServiceContent.
    /// </summary>
    /// <param name="pipToBeSent"></param>
    public static string SerializeIntoString<T>(T pipToBeSent)
    {
        // Create an instance of the XmlSerializer, to serialize the object into a string.
        var serializer = new XmlSerializer(typeof(T));
        using StringWriter textWriter = new();
        // Serialize and load textWriter with data.
        serializer.Serialize(textWriter, pipToBeSent);

        return textWriter.ToString();
    }
}