using System.Xml.Serialization;
using ChemStarCommon.Exceptions;
using IntelSap.Common.Inbound;
using IntelSap.WasteUpdate.Domain;
using Serilog;

namespace IntelSap.WasteUpdate._4C1;

public class Pip4C1PayloadConverter : IPayloadConverter<WasteUpdateEntity>
{
    public WasteUpdateEntity ConvertToPayload(string requestContents)
    {
        Log.Debug("Deserializing request into 4C1.");
        try
        {
            var serializer = new XmlSerializer(typeof(Models.WasteUpdate));
            using var reader = new StringReader(requestContents);
            var payload = (Models.WasteUpdate?) serializer.Deserialize(reader);
            if (payload == null)
                throw new ChemStarTechnicalException("Deserialized 4C1 payload was null.");
            return WasteUpdateEntity.Create(payload);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException(
                "Failed to deserialize 4C1 to Waste Update data.", e);
        }
    }
}