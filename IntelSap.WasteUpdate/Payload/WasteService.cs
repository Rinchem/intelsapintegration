using System.Text.Json;
using ChemStarCommon.Exceptions;
using ChemStarCoreApiHelper;
using ChemStarCoreApiHelper.Disposition.Payloads.v1;
using ChemStarWmsDataHelper.Models;
using IntelSap.WasteUpdate.Disposition;

namespace IntelSap.WasteUpdate.Payload;

public class WasteService
{
    private readonly IDispositionController _inventoryAdjuster;
    private readonly DispositionRequestBuilder _dispositionRequestBuilder;

    public WasteService
    (
        IDispositionController inventoryAdjuster,
        DispositionRequestBuilder dispositionRequestBuilder
    )
    {
        _inventoryAdjuster = inventoryAdjuster;
        _dispositionRequestBuilder = dispositionRequestBuilder;
    }

    internal record FailedDispositionItem
    (
        string? ErrorMessage,
        int? InventoryId,
        string? Lot,
        string? ProductNumber,
        string? ExistingHoldCode,
        string? NewHoldCode
    );

    private class DispositionRecord
    {
        public DispositionRecord(DispositionRequest request) => Request = request;

        internal DispositionRequest Request { get; }
    }

    public bool UpdateWaste(List<List<WmsInventoryV1>> toBeWasted)
    {
        if (!toBeWasted.Any()) return false;

        var disposition = _dispositionRequestBuilder.Build(toBeWasted);
        var record = new DispositionRecord(disposition);
        var response = _inventoryAdjuster.SubmitDisposition(disposition);

        if (response.IsSuccessful) return response.IsSuccessful;
        throw new ChemStarDataException(
            JsonSerializer.Serialize(GetFailedResponseInformation(response, record)));
    }

    private static IEnumerable<FailedDispositionItem> GetFailedResponseInformation
    (
        DispositionResponse response,
        DispositionRecord record
    ) => response.ItemResponses.Join(
        record.Request.Items!,
        responseItem => responseItem.RecordId,
        recordItem => recordItem.InventoryId.ToString(),
        (responseItem, recordItem) => new FailedDispositionItem
        (
            responseItem.StatusDetails,
            recordItem.InventoryId,
            recordItem.LotNumber,
            recordItem.PartNumber,
            recordItem.ExistingHoldCode,
            recordItem.HoldCode
        ));
}