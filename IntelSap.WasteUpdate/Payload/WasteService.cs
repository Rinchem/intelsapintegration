using System.Text.Json;
using ChemStarCommon.Exceptions;
using ChemStarCoreApiHelper;
using ChemStarCoreApiHelper.Disposition.Payloads.v1;
using ChemStarWmsDataHelper.Models;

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

    internal record FailedDispositionItem(
        string? ErrorMessage,
        int? InventoryId,
        string? Lot,
        string? ProductNumber,
        string? ExistingHoldCode,
        string? NewHoldCode
    );

    public DispositionResponse UpdateWaste(List<List<WmsInventoryV1>> toBeWasted)
    {
        if (!toBeWasted.Any())
            throw new ChemStarTechnicalException("No items given to build a DispositionRequest.");

        var disposition = _dispositionRequestBuilder.Build(toBeWasted);
        var response = _inventoryAdjuster.SubmitDisposition(disposition);

        if (response.IsSuccessful) return response;
        throw new ChemStarDataException(
            JsonSerializer.Serialize(GetFailedResponseInformation(response, disposition)));
    }

    private static IEnumerable<FailedDispositionItem> GetFailedResponseInformation
    (
        DispositionResponse response,
        DispositionRequest record
    ) => response.ItemResponses.Join(
        record.Items!,
        responseItem => responseItem.RecordId,
        recordItem => recordItem.InventoryId.ToString(),
        (responseItem, recordItem) => new FailedDispositionItem(
            responseItem.StatusDetails,
            recordItem.InventoryId,
            recordItem.LotNumber,
            recordItem.PartNumber,
            recordItem.ExistingHoldCode,
            recordItem.HoldCode));
}