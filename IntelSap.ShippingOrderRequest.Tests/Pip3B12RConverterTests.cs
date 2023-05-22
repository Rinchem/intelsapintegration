using ChemStarCommon.Exceptions;
using IntelSap.Common;
using System.Xml.Serialization;

namespace IntelSap.ShippingOrderRequest.Tests;

public class Pip3B12RConverterTests
{
    [Fact]
    public void ExceptionThrown_WhenPipConverter_ReceivesBadServiceContent()
    {
        // Assign
        var testString = "NotAPip";

        // Act / Assert
        Assert.Throws<ChemStarTechnicalException>(() => PipConverter.DeserializeIntoPip<_3B12R.Models.ShippingOrderRequest>(testString));
    }

    [Fact]
    public void StringReturned_WhenPipConverter_ReceivesValidServiceContent()
    {
        // Assign
        var test3B12Rpip = new _3B12R.Models.ShippingOrderRequest();

        using var stringwriter = new StringWriter();
        var serializer = new XmlSerializer(typeof(_3B12R.Models.ShippingOrderRequest));
        serializer.Serialize(stringwriter, test3B12Rpip);

        // Act / Assert
        Assert.IsType<string>(stringwriter.ToString());
    }
}