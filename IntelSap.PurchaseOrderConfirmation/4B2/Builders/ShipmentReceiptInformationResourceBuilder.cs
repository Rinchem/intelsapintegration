using ChemStarWmsDataHelper.Models;
using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class ShipmentReceiptInformationResourceBuilder
{
    public static ShipmentReceiptInformationResource Build(WmsOrderV1 wmsOrder) =>
        new()
        {
            ContainerTotalCount =
            {
                CountableAmount = 1
            },
            FreightReference =
            {
                ProprietaryDocumentIdentifier = wmsOrder.PurchaseOrderNumber ?? wmsOrder.Name
            },
            ReceiptDate =
            {
                DateTimeStamp = wmsOrder.ActualDeliverDate?.ToString(Configuration.DateTimeStringFormat) ?? ""
            },
            ShipmentReceiptReportDateTime =
            {
                DateTimeStamp = DateTime.Now.ToString(Configuration.DateTimeStringFormat)
            },
            ShipmentIdentifier =
            {
                ProprietaryReferenceIdentifier = "CLIENTONLYDB" //TODO get shipment from client only db
            },
            ReceivedBy = ReceivedByBuilder.Build(wmsOrder),
            ReceivedFrom = ReceivedFromBuilder.Build(wmsOrder),
            TransportedBy = TransportedByBuilder.Build(wmsOrder),
            ShipmentReceiptNotificationLineItem =
                ShipmentReceiptNotificationLineItemBuilder.Build(wmsOrder)
        };
}