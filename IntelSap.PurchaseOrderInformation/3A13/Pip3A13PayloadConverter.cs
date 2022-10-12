using System.Xml.Serialization;
using ChemStarCommon.Exceptions;
using IntelSap.Common.Inbound;
using IntelSap.PurchaseOrderInformation._3A13.Models;
using IntelSap.PurchaseOrderInformation.Domain;
using Serilog;

namespace IntelSap.PurchaseOrderInformation._3A13;

public class Pip3A13PayloadConverter : IPayloadConverter<PurchaseOrderEntity>
{
    public PurchaseOrderEntity ConvertToPayload(string requestContents)
    {
        Log.Debug("Deserializing request into 3A13.");
        try
        {
            var serializer = new XmlSerializer(typeof(PurchaseOrderInformationNotification));
            using var reader = new StringReader(requestContents);
            var payload = (PurchaseOrderInformationNotification?) serializer.Deserialize(reader);
            if (payload == null)
                throw new ChemStarTechnicalException("Deserialized 3A13 payload was null.");
            return PurchaseOrderEntity.Create(payload);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException(
                "Failed to deserialize 3A13 to Purchase Order Information data.", e);
        }
    }
}