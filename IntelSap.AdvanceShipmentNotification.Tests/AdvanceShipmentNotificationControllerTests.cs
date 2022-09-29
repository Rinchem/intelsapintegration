using IntelSap.AdvanceShipmentNotification.Tests.MockImplementations;
using IntelSapIntegration.AdvanceShipmentNotification;
using Microsoft.EntityFrameworkCore;

namespace IntelSap.AdvanceShipmentNotification.Tests
{
    public class AdvanceShipmentNotificationControllerTests
    {
        [Fact]
        public void EmailIsSent_WhenPullNewOrdersReturnsNull()
        {
            // Assign
            var emailController = new MockEmailController(Configuration.EmailOptions);
            var wmsController = new MockWmsOrdersController();
            var options = new DbContextOptionsBuilder().Options;
            var activityBoardDbController = new MockActivityBoardDbController(options);
            var reservationIdDbController = new MockReservationIdDbController();

            AdvanceShipmentNotificationController advanceShipmentNotificationController = new(
                emailController,
                wmsController,
                activityBoardDbController,
                Configuration.IsFinal3B2,
                reservationIdDbController,
                10
            );

            // Act
            advanceShipmentNotificationController.Start();

            // Assert

        }
    }
}