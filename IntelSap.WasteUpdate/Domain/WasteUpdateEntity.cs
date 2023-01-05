using ChemStarCommon.Exceptions;
using IntelSap.WasteUpdate._4C1.Models;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace IntelSap.WasteUpdate.Domain;

public class WasteUpdateEntity
{
    public string WasteType;
    public List<WasteUpdateDatum> LineItems { get; }

    public WasteUpdateEntity(Pip4C1 payload)
    {
        Log.Debug("Mapping waste update data from Pip4C1.");

        var wasteUpdateData = payload.InventoryReport.InventoryReportLineItem
            .Select(i => new WasteUpdateDatum(i))
            .ToList();

        if (wasteUpdateData.IsNullOrEmpty())
            throw new ChemStarDataException("No line items sent specify Waste Update payload.");

        // TODO: Double check the mapping for this request code.
        WasteType = payload.GlobalDocumentFunctionCode
                    ?? throw new ChemStarDataException("The GlobalDocumentFunctionCode was null.");
        LineItems = wasteUpdateData;
    }
}