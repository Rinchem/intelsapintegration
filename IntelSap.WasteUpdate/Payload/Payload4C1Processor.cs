using IntelSap.Common.Inbound;
using IntelSap.WasteUpdate.Domain;
using Serilog;

namespace IntelSap.WasteUpdate.Payload;

public class Payload4C1Processor : IPayloadProcessor<WasteUpdateEntity>
{
    public bool ProcessPayload(WasteUpdateEntity payload)
    {
        Log.Debug("Processing waste update data.");
        // TODO: Do something with the 4C1 data
        // Apply "WST" Hold Code to specified Lot in WMS (Lot, ProprietaryProduct
        // Query: Lot, PO# = ProprietaryProductId, OwnerCode = "INTEL"
        // If total quantity doesn't match 4C1 to WMS send an email noting quantities don't match
        // Email Rinchem (warehouse) operations notifying of necessary scrap
        return true;
    }
}