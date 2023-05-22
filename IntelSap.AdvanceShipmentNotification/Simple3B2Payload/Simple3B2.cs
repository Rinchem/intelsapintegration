using ChemStarWmsDataHelper.Models;
using IntelSap.Common.ReservationId.Models;

namespace IntelSap.AdvanceShipmentNotification.Simple3B2Payload;

public record Simple3B2(Simple3B2Info Info, List<Simple3B2LineItem> LineItems)
{
}

public record Simple3B2Info
{
    public string? IntelPlantCode { get; init; }
    public string? StorageLocation { get; init; }
    public string? GlobalCarrierCode { get; init; }
    public string ProprietaryReferenceId { get; init; }
    public string CostCode { get; init; }
    public string ProprietaryDocumentIdentifier { get; init; }
    public DateOnly ShipmentDate { get; init; }
    public string OrderId { get; set; }

    public Simple3B2Info(bool isFinalOrder,
        WmsOrderV1 wmsOrder,
        WmsOrderInventoryTransactionV1 wmsTransaction,
        ReservationIdStorage reservation, 
        WmsOrderLineV1 relevantLine)
    {
        IntelPlantCode =
            Configuration.IntelPlantCodeTable.GetAliasValueOrRawValue(wmsOrder.ShipFromWarehouseCode);
        StorageLocation =
            Configuration.ProductAliasTable.GetAliasObjectOrNull(wmsTransaction.Sku)?.StorageLocation ?? "RM01";
        GlobalCarrierCode =
            Configuration.CarrierServiceTable.GetAliasValueOrDefault(wmsOrder.CarrierService, "RCHM");

        OrderId = $"QS{("" + reservation.Id).PadLeft(6, '0')}";
        ProprietaryReferenceId =
            isFinalOrder ? $"{reservation.ReservationNumber}" : OrderId;
        CostCode =
            relevantLine.CostCode ?? "";
        ProprietaryDocumentIdentifier = isFinalOrder
            ? $"3PL_DM_IntelReservation_{reservation.ReservationNumber}" // + /{reservation.DeliveryNote}
            : $"3PL_DM_QS_{ProprietaryReferenceId}";
        ShipmentDate = isFinalOrder
            ? DateOnly.FromDateTime(wmsOrder.ActualShipDate ?? DateTime.Now)
            : DateOnly.FromDateTime(wmsTransaction.CreateStamp ?? DateTime.Now);
    }
}

public record Simple3B2LineItem(Simple3B2LineItemInfo Info, List<Simple3B2SubLineItem> SubLineItems)
{
    public int Quantity => SubLineItems.Sum(t => t.Quantity);
}

public record Simple3B2LineItemInfo
{
    public Simple3B2Info Simple3B2Info { get; init; }
    public string ProprietaryProductIdentifier { get; init; }
    public string UnitOfMeasure { get; init; }
    public decimal UnitOfMeasureConversionFactor { get; init; }

    //While the data structure indicates that this should only be at the sub line level
    //Intel has requested that we keep LineItem and SubLineItem 1 to 1 for now
    //LotNumber and LineNumber are included here so they can be accounted for in the grouping
    public string LotNumber { get; init; }
    public int LineNumber { get; init; }


    public Simple3B2LineItemInfo(Simple3B2Info simple3B2Info, WmsOrderInventoryTransactionV1 wmsTransaction)
    {
        var productAliasInfo = Configuration.ProductAliasTable.GetAliasObjectOrNull(wmsTransaction.Sku);
        Simple3B2Info =
            simple3B2Info;
        ProprietaryProductIdentifier =
            wmsTransaction.EndUserPartNumber ?? "";
        UnitOfMeasure = productAliasInfo?.IntelUom ?? "";
        UnitOfMeasureConversionFactor = productAliasInfo?.IntelUomConversionFactor ?? 1;
        LotNumber = wmsTransaction.Lot ?? "";
        LineNumber = wmsTransaction.OrderLineNumber ?? 0;
    }
}

public record Simple3B2SubLineItem(Simple3B2SubLineItemInfo Info, List<WmsOrderInventoryTransactionV1> Transactions)
{
    public int Quantity => Transactions.Sum(t =>
    {
        var conversionFactor = Info.Simple3B2LineItemInfo.UnitOfMeasureConversionFactor;
        return (int)(t.Quantity * conversionFactor);
    });
}

public record Simple3B2SubLineItemInfo
{
    public Simple3B2LineItemInfo Simple3B2LineItemInfo { get; init; }
    public string GlobalDocumentReferenceTypeCode { get; init; }
    public int LineNumber { get; init; }
    public string LotNumber { get; init; }

    public Simple3B2SubLineItemInfo(
        Simple3B2LineItemInfo simple3B2LineItemInfo,
        bool isFinalOrder,
        WmsOrderInventoryTransactionV1 wmsTransaction
    )
    {
        Simple3B2LineItemInfo =
            simple3B2LineItemInfo;
        GlobalDocumentReferenceTypeCode =
            isFinalOrder
                ? "Replenishment Order"
                : "Shipping Reference Identifier";
        LineNumber =
            wmsTransaction.OrderLineNumber ?? 0;
        LotNumber =
            wmsTransaction.Lot ?? "";
    }
}