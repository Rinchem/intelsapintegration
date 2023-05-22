using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class ShipmentReceiptInformationResourceBuilder
{
    public static ShipmentReceiptInformationResource Build(Simple4B2 simple4B2) =>
        new()
        {
            ContainerTotalCount =
            {
                CountableAmount = 1
            },
            FreightReference =
            {
                ProprietaryDocumentIdentifier = simple4B2.Header.LotNumber
            },
            ReceiptDate =
            {
                DateTimeStamp =
                    simple4B2.Header
                        .ReceiptDate //wmsOrder.ActualDeliverDate?.ToString(Configuration.DateTimeStringFormat) ?? ""
            },
            ShipmentReceiptReportDateTime =
            {
                DateTimeStamp = DateTime.Now.ToString(Configuration.DateTimeStringFormat)
            },
            TrackingReference = new List<TrackingReference>
            {
                // We do not have TrackingReference info but necessary to keep fields populated.
                new()
                {
                    GlobalTrackingReferenceTypeCode = "Packing Slip Number",
                    ProprietaryShipmentTrackingIdentifier = SetPackingSlipAndSleep()
                },
                new()
                {
                    GlobalTrackingReferenceTypeCode = "House Airwaybill Number",
                    ProprietaryShipmentTrackingIdentifier = "NA"
                },
                new()
                {
                    GlobalTrackingReferenceTypeCode = "Master Airwaybill Number",
                    ProprietaryShipmentTrackingIdentifier = "NA"
                }
            },
            ShipmentIdentifier =
            {
                ProprietaryReferenceIdentifier = simple4B2.Header.Shipment
            },
            ReceivedBy = ReceivedByBuilder.Build(simple4B2),
            ReceivedFrom = ReceivedFromBuilder.Build(simple4B2),
            TransportedBy = TransportedByBuilder.Build(simple4B2.Header),
            ShipmentReceiptNotificationLineItem =
                ShipmentReceiptNotificationLineItemBuilder.Build(simple4B2.LineItems, simple4B2.Header.GlobalCountryCode)
        };

    private static string SetPackingSlipAndSleep()
    {
        Thread.Sleep(10);
        return DateTime.Now.ToString("yyyyMMddhhmmssff");
    }
}