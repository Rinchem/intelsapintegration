using ChemStarCoreApiHelper.Payloads.MovementOrders.v1;
using IntelSap.PurchaseOrderInformation._3A13.Builder;
using IntelSap.PurchaseOrderInformation._3A13.Models;

namespace IntelSap.PurchaseOrderInformation.Payload;

public class Pip3A13MovementOrderBuilder
{
    public record HeaderInfo(string PurchaseOrderNumber, DateOnly ShipDate, string WarehouseCode);

    public static List<MovementOrderV1> BuildOrders(PurchaseOrderInformationNotification payload)
    {
        var flattenedItems = FlattenedPurchaseOrderRequestItem.BuildFromPurchaseOrderPayload(payload);

        var itemGroups = flattenedItems.GroupBy(line => new HeaderInfo(
            line.PurchaseOrderNumber,
            line.DeliveryDate,
            line.PlantCode
        ));

        //query local db for status of line groups
        //decide if anything needs to be cancelled

        return itemGroups
            .Select(BuildOrder)
            .ToList();
    }

    private static MovementOrderV1 BuildOrder(IGrouping<HeaderInfo, FlattenedPurchaseOrderRequestItem> lineGroup)
    {
        var headerInfo = lineGroup.Key;
        var lineItems = lineGroup.ToList();
        var movementOrder = new MovementOrderV1
        {
            ReferenceId = "INTELSAP_" + headerInfo.PurchaseOrderNumber,
            ReferenceValues = BuildReferenceValues(headerInfo),
            RequesterUsername = "jdenning@rinchem.com.csportalat", //TODO: change to appsetting
            IsExpedite = false,
            Comments = null,
            DropStop = BuildDropStop(headerInfo),
            IntegrationOptions = null,
            Items = BuildLineItems(lineItems)
        };
        return movementOrder;
    }

    private static StopV1 BuildDropStop(HeaderInfo headerInfo) =>
        new()
        {
            ArrivalDate = headerInfo.ShipDate,
            Location = new AddressV1
            {
                WarehouseCode = headerInfo.WarehouseCode
            }
        };

    private static List<ReferenceValueV1> BuildReferenceValues(HeaderInfo headerInfo) =>
        new()
        {
            new(
                StringReferencesV1.PurchaseOrderNumber,
                headerInfo.PurchaseOrderNumber
            )
        };

    private static IEnumerable<MovementItemV1> BuildLineItems(List<FlattenedPurchaseOrderRequestItem> lineItems)
    {
        return lineItems.Select(line =>
        {
            var movementItem = new MovementItemV1
            {
                ReferenceId = "" + line.LineNumber,
                OwnerCode = "INTEL",
                SupplierCode = line.SupplierCode,
                LotNumber = null,
                UnitOfMeasure = line.UnitOfMeasure,
                ProductNumber = line.ProductNumber,
                ProductNumberType = StringReferencesV1.OwnerPartNumber,
                Quantity = line.Quantity,
                FreightComments = null,
                WarehouseComments = null
            };
            return movementItem;
        });
    }
}