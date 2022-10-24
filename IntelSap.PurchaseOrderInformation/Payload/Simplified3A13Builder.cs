using IntelSap.PurchaseOrderInformation._3A13.Models;
using IntelSap.PurchaseOrderInformation.Payload;

namespace IntelSap.PurchaseOrderInformation._3A13.Builder;

public class Simplified3A13Builder
{
    public static List<Simplified3A13> Build(PurchaseOrderInformationNotification payload)
    {
        var flattenedItems = BuildSimplified3A13LineItems(payload);

        var itemGroups = flattenedItems.GroupBy(line => line.Header);

        return itemGroups
            .Select(group =>
                new Simplified3A13(group.Key, group.ToList())
            )
            .ToList();
    }

    private static IEnumerable<Simplified3A13LineItem> BuildSimplified3A13LineItems(
        PurchaseOrderInformationNotification payload)
    {
        var result = payload
            .PurchaseOrderInformation
            .ProductLineItem
            .SelectMany(
                lineItem => lineItem
                    .ProductSubLineItem
                    .Select(
                        subLineItem =>
                        {
                            var header = Simplified3A13Header.New(payload, lineItem, subLineItem);
                            return Simplified3A13LineItem.CreateInstance(header, payload, lineItem, subLineItem);
                        })
            );
        return result;
    }
}