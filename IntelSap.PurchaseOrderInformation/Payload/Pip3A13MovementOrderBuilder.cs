using ChemStarCoreApiHelper.Payloads.MovementOrders.v1;
using IntelSap.PurchaseOrderInformation.Domain;
using Serilog;

namespace IntelSap.PurchaseOrderInformation.Payload;

public class Pip3A13MovementOrderBuilder
{
    public static List<MovementOrderV1> BuildOrders(PurchaseOrderEntity payload)
    {
        Log.Debug("Creating orders.");
        // TODO: Generate MovementOrders from Pip3A13
        throw new NotImplementedException();
    }
}