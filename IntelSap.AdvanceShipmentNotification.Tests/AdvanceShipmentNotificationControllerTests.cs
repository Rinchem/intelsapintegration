using System.Xml.Serialization;
using ChemStarCommon.Exceptions;
using IntelSap.AdvanceShipmentNotification.Tests.MockImplementations;
using IntelSap.Common;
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
            var reservationIdDbController = new MockReservationIdDb();

            AdvanceShipmentProcessor advanceShipmentNotificationController = new(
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

        // [Fact]
        // public void ExceptionThrown_WhenPipConverter_ReceivesBadServiceContent()
        // {
        //     // Assign
        //     var testString = "NotAPip";
        //
        //     // Act / Assert
        //     Assert.Throws<ChemStarTechnicalException>(() =>
        //         PipConverter.DeserializeIntoPip<_3B12R.Models.ShippingOrderRequest>(testString));
        // }
        //
        // [Fact]
        // public void StringReturned_WhenPipConverter_ReceivesValidServiceContent()
        // {
        //     // Assign
        //     var test3B12Rpip = new _3B12R.Models.ShippingOrderRequest();
        //
        //     using var stringwriter = new StringWriter();
        //     var serializer = new XmlSerializer(typeof(_3B12R.Models.ShippingOrderRequest));
        //     serializer.Serialize(stringwriter, test3B12Rpip);
        //
        //     // Act / Assert
        //     Assert.IsType<string>(stringwriter.ToString());
        // }
    }
}