using ChemStarCoreApiHelper.Payloads.MovementOrders.v1;
using PurchaseOrderInformation.Domain;
using Serilog;

namespace PurchaseOrderInformation.Payload;

public class Pip3A13MovementOrderBuilder
{
    public static List<MovementOrderV1> BuildOrders(PurchaseOrderInformationEntity payload)
    {
        Log.Debug("Creating orders.");
        // TODO: Generate MovementOrders from Pip3A13
        throw new NotImplementedException();
    }
}