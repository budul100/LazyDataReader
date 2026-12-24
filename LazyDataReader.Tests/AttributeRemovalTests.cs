using System.Linq;
using LazyDataReader;
using LazyDataReader.Tests.Commons;
using Xunit;

namespace LazyDataReader.Tests;

public class AttributeRemovalTests
    : Base
{
    #region Public Methods

    [Fact]
    public void GetFromFile_PrefixedElementsWithPrefixPattern_ReadsData()
    {
        var data = Reader.GetFromFile<TrafficNetworkONS.TrafficNetwork>(
            path: GetPath("TrafficNetwork", "StandardTrafficNetworkExport_ONS-Prefix.xml"),
            removalPatterns: "ns1\\:");

        Assert.Equal("69009", data.NetworkPointAreas[0].NetworkPointAreaKey.ExternalNumber);
    }

    [Fact]
    public void GetFromFile_UnknownTypeAttributes_RemovesAttributes()
    {
        var data = Reader.GetFromFile<RailML2.RailML>(
            path: GetPath("railML", "Example_UnknownNamespace.xml"),
            classNamespace: "http://www.railml.org/schemas/2013",
            additionalNamespaces: default,
            removalPatterns: @"xsi\:type\=\""rhb[^\""]*\""");

        Assert.True(data.Infrastructure.OperationControlPoints.Length > 0);
    }

    [Fact]
    public void GetFromText_LargeTextWithPattern_KeepsText()
    {
        var name = string.Concat(Enumerable.Repeat("abc<>def ", 5000));

        var data = Reader.GetFromText<Item>(
            text: $"<item><Remove/><Name>{name.Replace("<", "&lt;").Replace(">", "&gt;")}</Name><Value>1</Value></item>",
            removalPatterns: "<Remove/>");

        Assert.Equal(name, data.Name);
    }

    [Fact]
    public void GetFromText_PatternRemovesWholeTag_ReadsData()
    {
        var data = Reader.GetFromText<Item>(
            text: "<item><Remove/><Name>a</Name><Value>1</Value></item>",
            removalPatterns: "<Remove/>");

        Assert.Equal("a", data.Name);
    }

    [Fact]
    public void GetFromText_WhitespaceOnlyPattern_IsIgnored()
    {
        var data = Reader.GetFromText<Item>(
            text: "<item><Name>a b</Name><Value>1</Value></item>",
            removalPatterns: " ");

        Assert.Equal("a b", data.Name);
    }

    #endregion Public Methods
}
