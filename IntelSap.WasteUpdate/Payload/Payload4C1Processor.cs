using IntelSapCommon.Inbound;
using Serilog;
using WasteUpdate.Domain;

namespace WasteUpdate.Payload;

public class Payload4C1Processor : IPayloadProcessor<WasteUpdateEntity>
{
    public bool ProcessPayload(WasteUpdateEntity payload)
    {
        Log.Debug("Processing of waste update data would happen here.");
        // TODO: Do something with the 4C1 data
        return true;
    }
}