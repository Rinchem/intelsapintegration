using System.Globalization;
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
                ProprietaryDocumentIdentifier = wmsOrder.PurchaseOrderNumber
            },
            ReceiptDate =
            {
                DateTimeStamp = wmsOrder.ActualDeliverDate.ToString() ?? ""
            },
            ShipmentReceiptReportDateTime =
            {
                DateTimeStamp = DateTime.Now.ToString(CultureInfo.InvariantCulture) //TODO needs formatting.
            },
            ShipmentIdentifier =
            {
                ProprietaryReferenceIdentifier = "TBD" //TODO get shipment from client only db
            },
            ReceivedBy = ReceivedByBuilder.Build(wmsOrder),
            ReceivedFrom = ReceivedFromBuilder.Build(),
            TransportedBy = TransportedByBuilder.Build(wmsOrder),
            ShipmentReceiptNotificationLineItem =
                ShipmentReceiptNotificationLineItemBuilder.Build(wmsOrder)
        };
}