using ChemStarWmsDataHelper.Models;
using IntelSap.Common;
using IntelSap.Common.PurchaseOrderDatabase.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public record Simple4B2(Simple4B2Header Header, List<Simple4B2Line> LineItems);

public record Simple4B2Line(Simple4B2ProductInfo ProductInfo, List<Simple4B2SubLine> SubLineItems);

public record Simple4B2SubLine(Simple4B2LotInfo Info, int Quantity);

public record Simple4B2Header
{
    public string ProprietaryDocumentIdentifier { get; init; }
    public string ReceiptDate { get; init; }
    public string Shipment { get; init; }
    public string ReceivedByLocationIdentifier { get; init; }
    public string PlantCode { get; init; }
    public string StorageLocation { get; init; }
    public string? SupplierCode { get; init; }
    public string? TransportedByBusinessIdentifier { get; init; }
    public string LotNumber { get; init; }
    public string GlobalCountryCode = "US";

    public Simple4B2Header(WmsOrderV1 wmsOrder, WmsOrderInventoryTransactionV1 transaction, PurchaseOrderLineItem? purchaseOrderLineItem)
    {
        LotNumber = transaction.Lot ?? "";
        ProprietaryDocumentIdentifier = "3PL_DM_" + (wmsOrder.PurchaseOrderNumber ?? wmsOrder.Name);
        ReceiptDate =
            wmsOrder.ActualDeliverDate?.ToString(Configuration.DateTimeStringFormat) ?? "";
        Shipment =
            wmsOrder.InventoryTransactions.Sum(t => /* multiply quantity by weight */ t.Quantity) + "_Gram"; 
        ReceivedByLocationIdentifier =
            Configuration.RinchemDuns +
            Configuration.WarehouseAliasTable.GetAliasValueOrRawValue(wmsOrder.ShipToWarehouseCode);
        PlantCode =
            Configuration.WarehouseAliasTable.GetAliasValueOrRawValue(wmsOrder.ShipToWarehouseCode) ?? "";
        StorageLocation =
            Configuration.StorageAliasTable.GetAliasValueOrRawValue(transaction.Sku) ?? "";
        SupplierCode =
            Configuration.SupplierAliasTable.GetAliasValueOrRawValue(wmsOrder.SupplierCode);
        TransportedByBusinessIdentifier =
            AliasMapping.CheckTable(wmsOrder.CarrierService, Configuration.CarrierAliasTable, true, "RCHM"); 
    }
}

public record Simple4B2ProductInfo
{
    public Simple4B2Header Header { get; init; }
    public string? PurchaseOrderNumber { get; init; }
    public string? PurchaseOrderLineNumber { get; init; }
    public string? UnitOfMeasure { get; init; }
    public string? ProprietaryProductIdentifier { get; init; }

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
        UnitOfMeasure = "Gram"; //TODO Forced 'Gram' for now for testing purposes. //wmsOrderTransaction.UnitOfMeasure;
        ProprietaryProductIdentifier = wmsOrderTransaction.EndUserPartNumber;
    }
}

public record Simple4B2LotInfo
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
        ExpirationDate = transaction.ManufacturerExpirationDate?.ToString("yyyyMMddZ");
    }
}

