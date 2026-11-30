using System.Linq;
using LazyDataReader;
using LazyDataReaderTests.Commons;
using Xunit;

namespace LazyDataReaderTests;

public class CommaReplacementTests
    : Base
{
    #region Public Methods

    [Fact]
    public void GetFromFile_RinfWithDecimalCommas_ReplacesCommas()
    {
        var data = Reader.GetFromFile<RINF.RINFData>(
            path: GetPath("RINF", "Example_RINF.xml"),
            replaceCommaInNumbers: true);

        Assert.Equal(2.834m, data.SectionOfLine.Single().SOLLength.Value);
    }

    [Theory]
    [InlineData("1,2", "1.2")]
    [InlineData("1,2,3", "1.2.3")]
    [InlineData("a,b", "a,b")]
    [InlineData("1,", "1,")]
    [InlineData(",1", ",1")]
    [InlineData("1, 2", "1, 2")]
    public void GetFromText_CommaInText_IsReplacedOnlyBetweenDigits(string name, string expected)
    {
        var data = Reader.GetFromText<Item>(
            text: $"<item><Name>{name}</Name><Value>1</Value></item>",
            replaceCommaInNumbers: true);

        Assert.Equal(expected, data.Name);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void GetFromText_CommasAcrossBufferBoundaries_AreReplaced(int padding)
    {
        var prefix = new string('x', padding);

        var data = Reader.GetFromText<Item>(
            text: $"<item><Name>{prefix}{string.Concat(Enumerable.Repeat("1,2ab", 3000))}</Name><Value>1</Value></item>",
            replaceCommaInNumbers: true);

        Assert.Equal(prefix + string.Concat(Enumerable.Repeat("1.2ab", 3000)), data.Name);
    }

    [Fact]
    public void GetFromText_DecimalComma_ReadsDecimal()
    {
        var data = Reader.GetFromText<Item>(
            text: "<item><Name>a</Name><Value>2,5</Value></item>",
            replaceCommaInNumbers: true);

        Assert.Equal(2.5m, data.Value);
    }

    #endregion Public Methods
}
