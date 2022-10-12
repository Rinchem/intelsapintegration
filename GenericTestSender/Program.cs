using _3B12R.TestSender._3A13.Pip3A13;
using _3B12R.TestSender._3B12R;
using _3B12R.TestSender._3B12R.Models._3B12R;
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

            Test3A13();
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
            List<ShippingOrderRequest> listOfOrders = new() { order };

            // Load into RnifController and send
            Rnif3B12RSenderController rnifSenderController = new(listOfOrders);
            rnifSenderController.SendOutNotifications();
        }

        private static void Test3A13()
        {
            // Build 3A13
            Pip3A13Payload purchaseOrderInfo = new();


        }
    }
}