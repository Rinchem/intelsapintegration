using ChemStarCommon.Exceptions;
using ChemStarCoreApiHelper;
using ChemStarCoreApiHelper.Disposition.Payloads.v1;
using ChemStarWmsDataHelper.Models;

namespace IntelSap.WasteUpdate.Disposition;

public class DispositionService
{
    private readonly IDispositionController _inventoryAdjuster;
    private readonly IDispositionRequestBuilder _dispositionRequestBuilder;

    public DispositionService
    (
        IDispositionController inventoryAdjuster,
        IDispositionRequestBuilder dispositionRequestBuilder
    )
    {
        _inventoryAdjuster = inventoryAdjuster;
        _dispositionRequestBuilder = dispositionRequestBuilder;
    }

    public record DispositionResults(
        DispositionItem Request,
        DispositionItemResponse Response);

    public IEnumerable<DispositionResults> SendDisposition(List<WmsInventoryV1> requestedInventory)
    {
        if (!requestedInventory.Any())
            throw new ChemStarDataException("No inventory given to build a DispositionRequest.");

        var disposition = _dispositionRequestBuilder.Build(requestedInventory);
        var response = _inventoryAdjuster.SubmitDisposition(disposition);

        return GetResponseInformation(response, disposition);
    }

    private static IEnumerable<DispositionResults> GetResponseInformation
    (
        DispositionResponse response,
        DispositionRequest request
    )
    {
        if (request.Items == null)
            throw new ChemStarTechnicalException("Null items in disposition response.");

        return response.ItemResponses.Join(
            request.Items,
            responseItem => responseItem.RecordId,
            recordItem => recordItem.InventoryId.ToString(),
            (responseItem, recordItem) => new DispositionResults(recordItem, responseItem));
    }
}