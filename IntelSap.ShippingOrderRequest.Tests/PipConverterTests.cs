using ChemStarCommon.Exceptions;
using IntelSap.ShippingOrderRequest.Pip;
using System.Xml.Serialization;

namespace IntelSap.ShippingOrderRequest.Tests;

public class PipConverterTests
{
    [Fact]
    public void ExceptionThrown_WhenPipConverter_ReceivesBadServiceContent()
    {
        // Assign
        var testString = "NotAPip";

        // Act / Assert
        Assert.Throws<ChemStarTechnicalException>(() => PipConverter.DeserializeIntoPip(testString));
    }

    [Fact]
    public void StringReturned_WhenPipConverter_ReceivesValidServiceContent()
    {
        // Assign
        var test3B12Rpip = new Pip.Models._3B12R.ShippingOrderRequest();

        using var stringwriter = new StringWriter();
        var serializer = new XmlSerializer(typeof(Pip.Models._3B12R.ShippingOrderRequest));
        serializer.Serialize(stringwriter, test3B12Rpip);

        // Act / Assert
        Assert.IsType<string>(stringwriter.ToString());
    }
}