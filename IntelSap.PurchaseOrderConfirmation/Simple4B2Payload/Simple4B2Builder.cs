using ChemStarWmsDataHelper.Models;
using IntelSap.Common.PurchaseOrderDatabase.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class Simple4B2Builder
{
    public static List<Simple4B2> BuildSimple4B2s(WmsOrderV1 wmsOrder, PurchaseOrder purchaseOrder)
    {
        //Build our lines first because we need to split the order into multiple groups
        //Each line contains the data necessary to create a full order
        var simple4B2Lines = BuildSimple4B2Lines(wmsOrder, purchaseOrder);
        //Group our lines by the header level data
        var linesByHeader = simple4B2Lines.GroupBy(line => line.ProductInfo.Header);
        //Create a Simple4B2 for each unique set of header level data
        return linesByHeader.Select(headerAndLines =>
            new Simple4B2(headerAndLines.Key, headerAndLines.ToList())
        ).ToList();
    }


    public static List<Simple4B2Line> BuildSimple4B2Lines(WmsOrderV1 wmsOrder, PurchaseOrder purchaseOrder)
    {
        var transactionsByLot = wmsOrder.InventoryTransactions.GroupBy(transaction =>
        {
            var purchaseOrderLine =
                purchaseOrder.LineItems?.FirstOrDefault(line =>
                    line.EndUserPartNumber == transaction.EndUserPartNumber);
            var simple4B2Header = new Simple4B2Header(wmsOrder, transaction, purchaseOrderLine);
            var simple4B2Product =
                new Simple4B2ProductInfo(simple4B2Header, transaction, purchaseOrder, purchaseOrderLine);
            var simple4B2Lot = new Simple4B2LotInfo(simple4B2Product, transaction);
            return simple4B2Lot;
        });
        var lotsByProduct = transactionsByLot.GroupBy(lot => lot.Key.Simple4B2ProductInfo);


        var simplified4B2Lines = lotsByProduct.Select(productAndLots =>
            new Simple4B2Line(
                productAndLots.Key,
                productAndLots.Select(lotAndTransactions =>
                    new Simple4B2SubLine(lotAndTransactions.Key,
                        (int)lotAndTransactions.Sum(transaction => transaction.Quantity)
                    )
                ).ToList()
            )
        ).ToList();
        return simplified4B2Lines;
    }
}