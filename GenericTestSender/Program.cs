using _3B12R.TestSender._3A13;
using _3B12R.TestSender._3A13.Pip3A13;
using _3B12R.TestSender._3B12R;
using _3B12R.TestSender._4C1Scrap;
using IntelSap.ShippingOrderRequest._3B12R.Models;
using IntelSap.WasteUpdate._4C1.Models;
using Serilog;
using Serilog.Events;

namespace _3B12R.TestSender
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            try
            {
                // Setup logger.
                Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Debug()
                    .WriteTo.File(Configuration.DebugLogsFilePath, retainedFileCountLimit: 5, rollingInterval: RollingInterval.Day)
                    .WriteTo.File(Configuration.LogsFilePath, LogEventLevel.Information, retainedFileCountLimit: 5, rollingInterval: RollingInterval.Day)
                    .WriteTo.Console(LogEventLevel.Debug)
                    .CreateLogger();
            }
            catch (Exception e)
            {
                Console.WriteLine(@$"Logger initialization failed. Program stopped. {e.Message} {e.StackTrace}");
                return;
            }

            // Each method below is the initialization method to start a RnifSender test for a specific pip.
            // Only the pip being tested needs to be uncommented.
            Test3B12R();

            // Test3A13();

            // Test4C1Scrap();
        }

        private static void Test4C1Scrap()
        {
            // Build 4C1 Scrap
            WasteUpdate wasteUpdateNotification = new();
            List<WasteUpdate> wasteUpdateList = new() { wasteUpdateNotification };

            Rnif4C1ScrapSenderController rnif4C1ScrapSender = new(wasteUpdateList);
            rnif4C1ScrapSender.SendOutNotifications();
        }

        private static void Test3B12R()
        {
            Log.Debug("Starting TestSender for 3B12R.");

            // Build 3B12R
            ShippingOrderRequest order = new();
            Log.Debug(
                $"Adding TestOrderNumber: {Configuration.OrderNumber} and ReservationNumber: {Configuration.ReservationNumber}");
            // Assign test OrderNumber.
            order.ThisDocumentIdentifier.ProprietaryDocumentIdentifier = Configuration.OrderNumber;
            // Assign test Reservation #.
            order.ShippingOrder.OrderInformation.OrderNumber.ProprietaryDocumentIdentifier = Configuration.ReservationNumber;

            order.ShippingOrder.ShipmentInformation.ShipTo.PartnerDescription.BusinessDescription.BusinessName.FreeFormText = "QS000080";

            List<ShippingOrderRequest> listOfOrders = new() { order };

            // Load into RnifController and send
            Rnif3B12RSenderController rnifSenderController = new(listOfOrders);
            rnifSenderController.SendOutNotifications();
        }

        private static void Test3A13()
        {
            // Build 3A13
            Pip3A13Payload purchaseOrderInfo = new();
            List<Pip3A13Payload> listOfOrders = new() { purchaseOrderInfo };

            Rnif3A13SenderController rnif3A13Sender = new(listOfOrders);
            rnif3A13Sender.SendOutNotifications();
        }
    }
}