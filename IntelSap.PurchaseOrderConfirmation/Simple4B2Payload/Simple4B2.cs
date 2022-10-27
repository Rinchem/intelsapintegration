using ChemStarWmsDataHelper.Models;
using IntelSap.Common.PurchaseOrderDatabase.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public record Simple4B2(Simple4B2Header Header, List<Simple4B2Line> LineItems);

public record Simple4B2Line(Simple4B2ProductInfo ProductInfo, List<Simple4B2SubLine> SubLineItems);

public record Simple4B2SubLine(Simple4B2LotInfo Info, int Quantity);

public class Simple4B2Header
{
    public string ProprietaryDocumentIdentifier { get; }
    public string ReceiptDate { get; }
    public string Shipment { get; }
    public string ReceivedByLocationIdentifier { get; }
    public string PlantCode { get; }
    public string StorageLocation { get; }
    public string? SupplierCode { get; }
    public string? TransportedByBusinessIdentifier { get; }

    public Simple4B2Header(WmsOrderV1 wmsOrder, PurchaseOrderLineItem? purchaseOrderLineItem)
    {
        ProprietaryDocumentIdentifier = "3PL_DM_" +
            (wmsOrder.PurchaseOrderNumber ?? wmsOrder.Name);
        ReceiptDate =
            wmsOrder.ActualDeliverDate?.ToString(Configuration.DateTimeStringFormat) ?? "";
        Shipment =
            wmsOrder.Shipment ??
            ""; //This may need to change, most likely want the customer shipment number but I don't think we currently have any way of collecting that
        ReceivedByLocationIdentifier =
            Configuration.RinchemDuns +
            Configuration.WarehouseAliasTable.GetAliasValueOrRawValue(wmsOrder.ShipToWarehouseCode);
        PlantCode =
            Configuration.WarehouseAliasTable.GetAliasValueOrRawValue(wmsOrder.ShipToWarehouseCode) ?? "";
        StorageLocation =
            purchaseOrderLineItem?.StorageLocation ?? "RM01";
        SupplierCode =
            Configuration.SupplierAliasTable.GetAliasValueOrRawValue(wmsOrder.SupplierCode);
        TransportedByBusinessIdentifier =
            Configuration.CarrierAliasTable.GetAliasValueOrRawValue(wmsOrder.CarrierService);
    }
}

public class Simple4B2ProductInfo
{
    public Simple4B2Header Header { get; }
    public string? PurchaseOrderNumber { get; }
    public string? PurchaseOrderLineNumber { get; }
    public string? UnitOfMeasure { get; }
    public string? ProprietaryProductIdentifier { get; set; }

    public Simple4B2ProductInfo(
        Simple4B2Header simple4B2Header,
        WmsOrderInventoryTransactionV1 wmsOrderTransaction,
        PurchaseOrder purchaseOrder,
        PurchaseOrderLineItem? purchaseOrderLineItem
    )
    {
        Header = simple4B2Header;
        PurchaseOrderNumber = purchaseOrder.PurchaseOrderNumber;
        PurchaseOrderLineNumber = purchaseOrderLineItem?.PurchaseOrderLineNumber ?? "";
        UnitOfMeasure = wmsOrderTransaction.UnitOfMeasure;
        ProprietaryProductIdentifier = wmsOrderTransaction.EndUserPartNumber;
    }
}

public class Simple4B2LotInfo
{
    public Simple4B2ProductInfo Simple4B2ProductInfo { get; init; }
    public string? LotNumber { get; init; }
    public string? ExpirationDate { get; init; }

    public Simple4B2LotInfo(
        Simple4B2ProductInfo simple4B2ProductInfo,
        WmsOrderInventoryTransactionV1 transaction
    )
    {
        Simple4B2ProductInfo = simple4B2ProductInfo;
        LotNumber = transaction.Lot;
        ExpirationDate = ""; //TODO: transaction.ExpirationDate?.ToString("yyyy-MM-dd");
    }
}

