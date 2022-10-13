using IntelSap.PurchaseOrderConfirmation._4B2.Models;

namespace IntelSap.PurchaseOrderConfirmation._4B2.Builders;

public class ReceivedFromBuilder
{
    public static ReceivedFrom Build() =>
        new()
        {
            PartnerDescription =
            {
                BusinessDescription =
                {
                    BusinessName =
                    {
                        FreeFormText = 123 //Convert.ToInt32(_order.SupplierCode); //TODO ALIAS table
                    }
                }
            }
        };
}