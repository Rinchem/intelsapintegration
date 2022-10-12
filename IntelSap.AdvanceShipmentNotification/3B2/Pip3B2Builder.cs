using ChemStarWmsDataHelper.Models;
using IntelSap.AdvanceShipmentNotification._3B2.Builders;

namespace IntelSap.AdvanceShipmentNotification._3B2;

public class Pip3B2Builder
{
    public static Models.AdvanceShipmentNotification Build(WmsOrderV1 order) =>
        new()
        {
            AdvancedShipmentNotification = AdvancedShipmentNotificationBuilder.Build(order),
            FromRole = FromRoleBuilder.Build(),
            ToRole = ToRoleBuilder.Build(),
            GlobalDocumentFunctionCode = "Request",
            ThisDocumentGenerationDateTime =
            {
                DateTimeStamp = DateTime.Now.ToString() //TODO needs formatting.
            },
            ThisDocumentIdentifier =
            {
                ProprietaryDocumentIdentifier = "3PL_DM_" //TODO 3PL_DM_ + Reservation# or DeliveryNote#
            }
        };
}