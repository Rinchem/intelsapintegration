using ChemStarWmsDataHelper.Models;
using IntelSapIntegration.AdvanceShipmentNotification.Pip.Builders;

namespace IntelSapIntegration.AdvanceShipmentNotification.Pip;

public class PipBuilder
{
    public static Models._3B2.AdvanceShipmentNotification Build(WmsOrderV1 order) =>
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