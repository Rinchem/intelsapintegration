using ChemStarCommon.Exceptions;
using IntelSap.Common;
using IntelSap.Common.Inbound;
using IntelSap.PurchaseOrderInformation._3A13.Models;
using Serilog;

namespace IntelSap.PurchaseOrderInformation._3A13;

public class Pip3A13PayloadConverter : IPayloadConverter<PurchaseOrderInformationNotification>
{
    public PurchaseOrderInformationNotification ConvertToPayload(string requestContents)
    {
        Log.Debug("Deserializing request into 3A13.");
        try
        {
            return PipConverter.DeserializeIntoPip<PurchaseOrderInformationNotification>(
                requestContents);
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException(
                "Failed to deserialize 3A13 to Purchase Order Information data.", e);
        }
    }
}