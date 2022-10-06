using _3B12R.TestSender.Pip.Models._3B12R;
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

            Log.Debug("Starting TestSender for 3B12R.");

            // Build 3B12R
            ShippingOrderRequest order = new();
            Log.Debug($"Adding TestOrderNumber: {Configuration.OrderNumber} and ReservationNumber: {Configuration.ReservationNumber}");
            // Assign test OrderNumber.
            order.ThisDocumentIdentifier.ProprietaryDocumentIdentifier = Configuration.OrderNumber;
            // Assign test Reservation #.
            order.ShippingOrder.OrderInformation.OrderNumber.ProprietaryDocumentIdentifier = Configuration.ReservationNumber;
            List<ShippingOrderRequest> listOfOrders = new() { order };

            // Load into RnifController and send
            RnifSenderController rnifSenderController = new(listOfOrders);
            rnifSenderController.SendOutNotifications();
        }
    }
}