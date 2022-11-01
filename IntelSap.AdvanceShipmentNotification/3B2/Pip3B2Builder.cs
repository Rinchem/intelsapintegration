using ChemStarCommon.Exceptions;
using IntelSap.AdvanceShipmentNotification._3B2.Builders;
using IntelSap.AdvanceShipmentNotification.Simple3B2Payload;

namespace IntelSap.AdvanceShipmentNotification._3B2;

public class Pip3B2Builder
{
    public static Models.AdvanceShipmentNotification Build(bool isFinal3B2, Simple3B2 simple3B2)
    {
        try
        {
            Models.AdvanceShipmentNotification pip3B2 = new()
            {
                AdvancedShipmentNotification = AdvancedShipmentNotificationBuilder.Build(isFinal3B2, simple3B2),
                FromRole = FromRoleBuilder.Build(),
                ToRole = ToRoleBuilder.Build(),
                GlobalDocumentFunctionCode = "Request",
                ThisDocumentGenerationDateTime =
                {
                    DateTimeStamp = DateTime.Now.ToString("yyyyMMddThhMMss.fffZ")
                },
                ThisDocumentIdentifier =
                {
                    ProprietaryDocumentIdentifier = simple3B2.Info.ProprietaryDocumentIdentifier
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