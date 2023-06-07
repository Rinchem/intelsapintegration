using ChemStarCoreApiHelper.MovementOrder.Payloads.v1;
using IntelSap.Common.PurchaseOrderDatabase.Models;
using System;

namespace IntelSap.PurchaseOrderInformation.Payload;

public class Pip3A13MovementOrderBuilder
{
    public static List<MovementOrderV1> BuildOrders(
        List<Simplified3A13> simplified3A13s,
        Dictionary<UniqueOrderKey, PurchaseOrder> existingPurchaseOrders)
    {
        return simplified3A13s
            .Select(simplified3A13 =>
            {
                var uniqueOrderKey = new UniqueOrderKey(simplified3A13);
                var existingPurchaseOrder = existingPurchaseOrders.GetValueOrDefault(uniqueOrderKey);
                return BuildOrder(simplified3A13, existingPurchaseOrder);
            })
            .ToList();
    }

    private static MovementOrderV1 BuildOrder(Simplified3A13 simplified3A13, PurchaseOrder? existingPurchaseOrder)
    {
        var headerInfo = simplified3A13.Header;
        var lineItems = simplified3A13.Items;
        var formattedDateTime = new DateTime(headerInfo.ShipDate.Year, headerInfo.ShipDate.Month, headerInfo.ShipDate.Day).ToString("yyyy-MM-dd");

        var movementOrder = new MovementOrderV1
        {
            ReferenceId =
                $"{Configuration.ReferenceIdPrefix}_{headerInfo.PurchaseOrderNumber}_{formattedDateTime}_{existingPurchaseOrder?.NumberOfTimesCancelled ?? 0}",
            ReferenceValues = BuildReferenceValues(headerInfo),
            RequesterUsername = "jdenning@rinchem.com.csportalat", //TODO: change to appsetting
            IsExpedite = false,
            Comments = null,
            DropStop = BuildDropStop(headerInfo),
            IntegrationOptions = null,
            Items = BuildLineItems(lineItems),
            ClientOnlyData = ClientOnlyDataBuilder.BuildClientOnlyHeaderData(existingPurchaseOrder, headerInfo)
        };
        return movementOrder;
    }

    private static StopV1 BuildDropStop(Simplified3A13Header simplified3A13Header) =>
        new()
        {
            ArrivalDate = simplified3A13Header.ShipDate,
            Location = new AddressV1
            {
                WarehouseCode = simplified3A13Header.WarehouseCode
            }
        };

    private static List<ReferenceValueV1> BuildReferenceValues(Simplified3A13Header simplified3A13Header) =>
        new()
        {
            new ReferenceValueV1(
                StringReferencesV1.PurchaseOrderNumber,
                simplified3A13Header.PurchaseOrderNumber
            )
        };

    private static IEnumerable<MovementItemV1> BuildLineItems(List<Simplified3A13LineItem> simplified3A13LineItems)
    {
        return simplified3A13LineItems.Select(simplified3A13LineItem =>
        {
            var movementItem = new MovementItemV1
            {
                ReferenceId = "" + simplified3A13LineItem.LineNumber,
                OwnerCode = "INTEL",
                SupplierCode = simplified3A13LineItem.SupplierCode,
                LotNumber = "*",
                UnitOfMeasure = simplified3A13LineItem.UnitOfMeasure,
                ProductNumber = simplified3A13LineItem.ProductNumber,
                ProductNumberType = StringReferencesV1.OwnerPartNumber,
                Quantity = simplified3A13LineItem.Quantity,
                FreightComments = null,
                WarehouseComments = null,
                ClientOnlyData = ClientOnlyDataBuilder.BuildClientOnlyLineData(simplified3A13LineItem)
            };
            return movementItem;
        });
    }
}