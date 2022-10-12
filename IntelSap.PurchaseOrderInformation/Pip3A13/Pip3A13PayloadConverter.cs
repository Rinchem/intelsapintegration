using ChemStarCommon.Exceptions;
using PurchaseOrderInformation.Domain;
using Serilog;
using System.Xml.Serialization;
using IntelSapCommon.Inbound;

namespace PurchaseOrderInformation.Pip3A13;

public class Pip3A13PayloadConverter : IPipPayloadConverter<PurchaseOrderInformationEntity>
{
    public PurchaseOrderInformationEntity CreatePayloadFromRequest(string requestContents)
    {
        Log.Debug("Deserializing request into 3A13.");

        try
        {
            var serializer = new XmlSerializer(typeof(Pip3A13Payload));
            using var reader = new StringReader(requestContents);
            var payload = (Pip3A13Payload?) serializer.Deserialize(reader);
            if (payload == null)
                throw new ChemStarTechnicalException(
                    "Deserialized 3A13 payload was null.");
            return PurchaseOrderInformationEntity.Create(payload);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException(
                "Failed to deserialize 3A13 to Purchase Order Information data.", e);
        }
    }
}