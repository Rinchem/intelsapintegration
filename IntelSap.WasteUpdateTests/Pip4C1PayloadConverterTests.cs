using System.Collections;
using ChemStarCommon.Exceptions;
using IntelSap.WasteUpdate._4C1;

namespace IntelSap.WasteUpdateTests;

public class Pip4C1PayloadConverterTests
{
    [Theory]
    [ClassData(typeof(GoodTestData))]
    public void GoodDataConverted(WasteUpdatePayload payload)
    {
        var converter = new Pip4C1PayloadConverter();
        var wasteUpdate = converter.ConvertToPayload(payload.Payload);

        var lineItemCount = payload.WasteUpdateData.Count;
        Assert.Equal(lineItemCount, wasteUpdate.LineItems.Count);

        for (var i = 0; i < lineItemCount; i++)
        {
            Assert.Equal(
                Convert.ToDecimal(payload.WasteUpdateData[i].ProductQuantity),
                wasteUpdate.LineItems[i].ProductQuantity);
            Assert.Equal(
                payload.WasteUpdateData[i].ProprietaryLotId,
                wasteUpdate.LineItems[i].ProprietaryLotId);
            Assert.Equal(
                payload.WasteUpdateData[i].ProprietaryProductId,
                wasteUpdate.LineItems[i].ProprietaryProductId);
        }
    }

    [Theory]
    [ClassData(typeof(BadTestData))]
    public void BadDataThrowsException(WasteUpdatePayload payload)
    {
        var converter = new Pip4C1PayloadConverter();
        Assert.Throws<ChemStarDataException>(() =>
            converter.ConvertToPayload(payload.Payload));
    }
}

public class GoodTestData : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return new object[] {WasteUpdateTestData.SingletonPayload};
        yield return new object[] {WasteUpdateTestData.MultiPayload};
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public class BadTestData : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return new object[] {WasteUpdateTestData.NonNumericQuantityPayload};
        yield return new object[] {WasteUpdateTestData.EmptyFieldPayload};
        yield return new object[] {WasteUpdateTestData.UnexpectedXmlPayload};
        yield return new object[] {WasteUpdateTestData.EmptyPayload};
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public class WasteUpdateTestData
{
    private static readonly WasteUpdatePayload.WasteUpdateDatum GoodDatumA = new(
        "UWC088888",
        "6000.000",
        "M12046-002"
    );

    private static readonly WasteUpdatePayload.WasteUpdateDatum GoodDatumB = new(
        "LEET1337",
        "9001.000",
        "JB007-MI6"
    );

    private static readonly WasteUpdatePayload.WasteUpdateDatum NonNumericQuantityDatum = new(
        "UWC088888",
        "QWERTY",
        "M12046-002"
    );

    private static readonly WasteUpdatePayload.WasteUpdateDatum EmptyFieldDatum = new(
        "UWC088888",
        "12345.678",
        ""
    );

    private static readonly WasteUpdatePayload.WasteUpdateDatum UnexpectedXmlDatum = new(
        "<UnexpectedField>\r\nSomeData\r\n</UnexpectedField>\r\n",
        "12345.678",
        ""
    );

    public static readonly WasteUpdatePayload SingletonPayload = new(
        new List<WasteUpdatePayload.WasteUpdateDatum> {GoodDatumA});

    public static readonly WasteUpdatePayload MultiPayload = new(
        new List<WasteUpdatePayload.WasteUpdateDatum> {GoodDatumA, GoodDatumB});

    public static readonly WasteUpdatePayload EmptyPayload = new(
        new List<WasteUpdatePayload.WasteUpdateDatum> { });

    public static readonly WasteUpdatePayload NonNumericQuantityPayload = new(
        new List<WasteUpdatePayload.WasteUpdateDatum> {GoodDatumA, NonNumericQuantityDatum});

    public static readonly WasteUpdatePayload EmptyFieldPayload = new(
        new List<WasteUpdatePayload.WasteUpdateDatum> {GoodDatumA, EmptyFieldDatum});

    public static readonly WasteUpdatePayload UnexpectedXmlPayload = new(
        new List<WasteUpdatePayload.WasteUpdateDatum> {GoodDatumA, UnexpectedXmlDatum});
}