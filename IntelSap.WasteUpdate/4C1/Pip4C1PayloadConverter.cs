using ChemStarCommon.Exceptions;
using IntelSap.Common;
using IntelSap.Common.Inbound;
using IntelSap.WasteUpdate._4C1.Models;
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
            var payload = PipConverter.DeserializeIntoPip<Pip4C1>(requestContents);
            return WasteUpdateEntity.Create(payload);
        }
        catch (Exception e)
        {
            throw new ChemStarDataException("Failed to deserialize 4C1 to Waste Update data.", e);
        }
    }
}