using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class ReceivedFromBuilder
{
    public static ReceivedFrom Build(Simple4B2 simple4B2) =>
        new()
        {
            PartnerDescription =
            {
                BusinessDescription =
                {
                    BusinessName = new BusinessName
                    {
                        FreeFormText = simple4B2.Header.SupplierCode //TODO ALIAS table
                    }
                },
                GlobalPartnerClassificationCode = "Original Equipment Manufacturer" //,
                //PhysicalLocation = new PhysicalLocation()
            }
        };
}