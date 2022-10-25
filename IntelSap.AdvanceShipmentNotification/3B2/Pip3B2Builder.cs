using ChemStarCommon.Exceptions;
using ChemStarWmsDataHelper.Models;
using IntelSap.AdvanceShipmentNotification._3B2.Builders;

namespace IntelSap.AdvanceShipmentNotification._3B2;

public class Pip3B2Builder
{
    public static Models.AdvanceShipmentNotification Build(bool isFinal3B2, WmsOrderV1 order, string? groupCostCode,
        List<WmsOrderInventoryTransactionV1> groupedLines)
    {
        try
        {
            Models.AdvanceShipmentNotification pip3B2 = new()
            {
                AdvancedShipmentNotification =
                    AdvancedShipmentNotificationBuilder.Build(isFinal3B2, order, groupedLines),
                FromRole = FromRoleBuilder.Build(),
                ToRole = ToRoleBuilder.Build(),
                GlobalDocumentFunctionCode = "Request",
                ThisDocumentGenerationDateTime =
                {
                    DateTimeStamp = DateTime.Now.ToString("yyyyMMddThhMMss.sssZ")
                },
                ThisDocumentIdentifier =
                {
                    ProprietaryDocumentIdentifier = "3PL_DM_" //TODO 3PL_DM_ + Reservation# or DeliveryNote#
                }
            };

            return pip3B2;
        }
        catch (Exception e)
        {
            throw new ChemStarTechnicalException("Failed to create 3B2 PIP.", e);
        }
    }
}