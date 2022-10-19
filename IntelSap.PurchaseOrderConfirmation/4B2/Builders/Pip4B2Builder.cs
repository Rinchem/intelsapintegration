using ChemStarWmsDataHelper.Models;
using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class Pip4B2Builder
{
    public static ShipmentReceiptNotification Build(WmsOrderV1 wmsOrder) =>
        new()
        {
            GlobalDocumentFunctionCode = "Request",
            ThisDocumentGenerationDateTime =
            {
                // This Document Info.
                DateTimeStamp = DateTime.Now.ToString(Configuration.DateTimeStringFormat) //TODO needs formatting.
            },
            ThisDocumentIdentifier =
            {
                ProprietaryDocumentIdentifier = wmsOrder.PurchaseOrderNumber ?? wmsOrder.Name
            },
            FromRole = FromRoleBuilder.Build(),
            ToRole = ToRoleBuilder.Build(),
            ShipmentReceiptInformationResource =
                ShipmentReceiptInformationResourceBuilder.Build(wmsOrder)
        };
}