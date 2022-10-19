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
                ProprietaryDocumentIdentifier = simple4B2.Header.ProprietaryDocumentIdentifier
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
            ShipmentIdentifier =
            {
                //This may need to change, most likely want the customer shipment number but I don't think we have any way of collecting that
                ProprietaryReferenceIdentifier = simple4B2.Header.Shipment
            },
            ReceivedBy = ReceivedByBuilder.Build(simple4B2),
            ReceivedFrom = ReceivedFromBuilder.Build(simple4B2),
            TransportedBy = TransportedByBuilder.Build(simple4B2.Header),
            ShipmentReceiptNotificationLineItem =
                ShipmentReceiptNotificationLineItemBuilder.Build(simple4B2.LineItems)
        };
}