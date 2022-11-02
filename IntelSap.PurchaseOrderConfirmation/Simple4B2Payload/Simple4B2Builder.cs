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
        //Build our sub lines first because we may need to split or join the lines
        var simple4B2SubLines = BuildSimple4B2SubLines(wmsOrder, purchaseOrder);

        var simplified4B2Lines = simple4B2SubLines
            //Group our sub lines by the line level data
            .GroupBy(simple4B2SubLine => simple4B2SubLine.Info.Simple4B2ProductInfo)
            //Create a Simple4B2Line for each unique set of line level data
            .Select(group => new Simple4B2Line(group.Key, group.ToList())
            ).ToList();
        return simplified4B2Lines;
    }

    private static List<Simple4B2SubLine> BuildSimple4B2SubLines(WmsOrderV1 wmsOrder, PurchaseOrder purchaseOrder)
    {
        return wmsOrder.InventoryTransactions
            //Group our transactions by the sub line level data
            .GroupBy(transaction =>
            {
                var purchaseOrderLine =
                    purchaseOrder.LineItems?.FirstOrDefault(line =>
                        line.EndUserPartNumber == transaction.EndUserPartNumber);
                var simple4B2Header = new Simple4B2Header(wmsOrder, transaction, purchaseOrderLine);
                var simple4B2Product =
                    new Simple4B2ProductInfo(simple4B2Header, transaction, purchaseOrder, purchaseOrderLine);
                var simple4B2Lot = new Simple4B2LotInfo(simple4B2Product, transaction);
                return simple4B2Lot;
            })
            //Create a Simple4B2SubLine for each unique set of sub line level data
            .Select(group => new Simple4B2SubLine(group.Key, group.ToList()))
            .ToList();
    }
}