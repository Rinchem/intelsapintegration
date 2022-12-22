using ChemStarWmsDataHelper.Models;
using IntelSap.Common.ReservationId;
using IntelSap.Common.ReservationId.Models;
using Serilog;

namespace IntelSap.AdvanceShipmentNotification.Simple3B2Payload
{
    public class Simple3B2Builder
    {
        private readonly IReservationIdDb _reservationDb;

        public Simple3B2Builder(IReservationIdDb reservationDb)
        {
            _reservationDb = reservationDb;
        }

        public List<Simple3B2> Build(
            bool isFinalOrder,
            WmsOrderV1 wmsOrder,
            ReservationIdStorage reservationInfo
        )
        {
            //Build our lines first because we need to split the order into multiple groups
            var simple3B2Lines = BuildSimple3B2Lines(isFinalOrder, wmsOrder)
                .OrderBy(line => line.Info.LineNumber);

            var simple3B2s = simple3B2Lines
                //Group our lines by the header level data
                .GroupBy(line => line.Info.Simple3B2Info)
                //Create a Simple3B2 for each unique set of header level data
                .Select(group =>
                    new Simple3B2(
                        group.Key,
                        group.ToList()
                    ))
                .ToList();

            return simple3B2s;
        }


        private List<Simple3B2LineItem> BuildSimple3B2Lines(
            bool isFinalOrder,
            WmsOrderV1 wmsOrder
        )
        {
            //Build our sub lines first because we may need to split or join the lines
            var simple3B2SubLines = BuildSimple3B2SubLines(isFinalOrder, wmsOrder);

            var simple3B2LineItems = simple3B2SubLines
                //Group our sub lines by the line level data
                .GroupBy(subLine => subLine.Info.Simple3B2LineItemInfo)
                //Create a Simple3B2LineItem for each unique set of line level data
                .Select(group => new Simple3B2LineItem(
                    group.Key,
                    group.ToList()
                ))
                .ToList();
            return simple3B2LineItems;
        }

        private List<Simple3B2SubLineItem> BuildSimple3B2SubLines(
            bool isFinalOrder,
            WmsOrderV1 wmsOrder
        )
        {
            var subLines = wmsOrder
                .InventoryTransactions
                //Group our transactions by the sub line level data
                .GroupBy(wmsTransaction =>
                {
                    var relevantLine = wmsOrder.Lines.FirstOrDefault(line => line.Number == wmsTransaction.OrderLineNumber);
                    var costCode = relevantLine?.CostCode ?? "";

                    var reservationInfo =
                        CreateOrRetrieveReservationInfo(isFinalOrder, wmsOrder.Name, costCode);

                    var simple3B2Info = new Simple3B2Info(isFinalOrder, wmsOrder, wmsTransaction, reservationInfo, relevantLine);
                    var simple3B2LineItemInfo = new Simple3B2LineItemInfo(simple3B2Info, wmsTransaction);
                    var simple3B2SubLineItemInfo =
                        new Simple3B2SubLineItemInfo(simple3B2LineItemInfo, isFinalOrder, wmsTransaction);
                    return simple3B2SubLineItemInfo;
                })
                //Create a Simple3B2SubLineItem for each unique set of sub line level data
                .Select(group => new Simple3B2SubLineItem(
                    group.Key,
                    group.ToList()
                ))
                .ToList();
            return subLines;
        }

        private readonly Dictionary<string, ReservationIdStorage> _localReservationMap = new();

        private ReservationIdStorage CreateOrRetrieveReservationInfo(bool isFinal3B2, string orderName, string costCode)
        {
            var key = orderName + "_" + costCode;
            if (_localReservationMap.ContainsKey(key)) return _localReservationMap[key];

            if (!isFinal3B2)
            {
                // Initial 3B2 stores OrderInfo.
                Log.Debug($"Storing Order {orderName} and " +
                          $"GroupCostCode: {costCode} into ReservationId database.");
                _localReservationMap.Add(key, _reservationDb.StoreOrderInfo(orderName, costCode));
            }
            else
            {
                // Final 3B2 assigns ReservationId
                var reservation = _reservationDb.FindMatchingRecords(orderName, costCode).FirstOrDefault();
                Log.Debug($"Retrieved ReservationId {reservation.Id} from database for Order {orderName}.");
                _localReservationMap.Add(key, reservation);
            }

            return _localReservationMap[key];
        }
    }
}
