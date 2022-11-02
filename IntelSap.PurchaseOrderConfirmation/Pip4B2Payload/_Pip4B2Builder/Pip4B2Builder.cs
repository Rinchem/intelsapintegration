using ChemStarWmsDataHelper.Models;
using IntelSap.Common.PurchaseOrderDatabase.Models;
using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class Pip4B2Builder
{
    public static List<Pip4B2> Build(WmsOrderV1 order, PurchaseOrder purchaseOrder)
    {
        //Create simple4B2s as an intermediary step in our mapping
        var simple4B2s = Simple4B2Builder.BuildSimple4B2s(order, purchaseOrder);
        //Create Full 4B2s based on the simple4B2s
        return simple4B2s
            .Select(Build)
            .ToList();
    }

    public static Pip4B2 Build(Simple4B2 simple4B2) =>
        new()
        {
            GlobalDocumentFunctionCode = "Request",
            ThisDocumentGenerationDateTime =
            {
                DateTimeStamp = DateTime.Now.ToString(Configuration.DateTimeStringFormat)
            },
            ThisDocumentIdentifier =
            {
                ProprietaryDocumentIdentifier = "3PL_DM_" + simple4B2.Header.ProprietaryDocumentIdentifier
            },
            FromRole = FromRoleBuilder.Build(),
            ToRole = ToRoleBuilder.Build(),
            ShipmentReceiptInformationResource = ShipmentReceiptInformationResourceBuilder.Build(simple4B2)
        };
}