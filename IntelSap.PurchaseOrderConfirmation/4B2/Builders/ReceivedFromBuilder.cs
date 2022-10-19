using ChemStarWmsDataHelper.Models;
using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class ReceivedFromBuilder
{
    public static ReceivedFrom Build(WmsOrderV1 wmsOrder) =>
        new()
        {
            PartnerDescription =
            {
                BusinessDescription =
                {
                    BusinessName = new BusinessName
                    {
                        FreeFormText = wmsOrder.SupplierCode //TODO ALIAS table
                    }
                },
                GlobalPartnerClassificationCode = "Original Equipment Manufacturer" //,
                //PhysicalLocation = new PhysicalLocation()
            }
        };
}