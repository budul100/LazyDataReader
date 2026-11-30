using LazyDataReader;
using LazyDataReaderTests.Commons;
using Xunit;

namespace LazyDataReaderTests;

public class NamespaceTests
    : Base
{
    #region Public Methods

    [Fact]
    public void GetFromFile_AdditionalNamespaceInAttributes_ReadsAttributes()
    {
        var data = Reader.GetFromFile<TrafficNetworkWNS.TrafficNetwork>(
            path: GetPath("TrafficNetwork", "StandardTrafficNetworkExport_WNS-AttrNS.xml"),
            classNamespace: "http://intf.mb.ivu.de/",
            additionalNamespaces: ["http://test.de/"]);

        Assert.Equal("69009", data.networkPointAreas[0].networkPointAreaKey.externalNumber1);
    }

    [Fact]
    public void GetFromFile_AdditionalNamespaceInAttributes_ReadsElementsOfAdditionalNamespace()
    {
        var data = Reader.GetFromFile<TrafficNetworkWNS.TrafficNetwork>(
            path: GetPath("TrafficNetwork", "StandardTrafficNetworkExport_WNS-AttrNS.xml"),
            classNamespace: "http://intf.mb.ivu.de/",
            additionalNamespaces: ["http://test.de/"]);

        Assert.Equal(2019, data.networkPointAreas[0].validity.fromDate.Year);
    }

    [Fact]
    public void GetFromFile_AdditionalNamespaceInElements_ReadsElementsOfAdditionalNamespace()
    {
        var data = Reader.GetFromFile<TrafficNetworkWNS.TrafficNetwork>(
            path: GetPath("TrafficNetwork", "StandardTrafficNetworkExport_WNS-OtherNS.xml"),
            classNamespace: "http://intf.mb.ivu.de/",
            additionalNamespaces: ["http://test.de/"]);

        Assert.Equal(2019, data.networkPointAreas[0].validity.fromDate.Year);
    }

    [Fact]
    public void GetFromFile_AdditionalNamespaceInElements_ReadsElementsOfFileNamespace()
    {
        var data = Reader.GetFromFile<TrafficNetworkWNS.TrafficNetwork>(
            path: GetPath("TrafficNetwork", "StandardTrafficNetworkExport_WNS-OtherNS.xml"),
            classNamespace: "http://intf.mb.ivu.de/",
            additionalNamespaces: ["http://test.de/"]);

        Assert.Equal("69009", data.networkPointAreas[0].networkPointAreaKey.externalNumber);
    }

    [Fact]
    public void GetFromFile_AttributesWithoutNamespaceAndClassWithNamespace_ReadsAttributes()
    {
        var data = Reader.GetFromFile<TrafficNetworkWNS.TrafficNetwork>(
            path: GetPath("TrafficNetwork", "StandardTrafficNetworkExport_ONS-Attr.xml"),
            classNamespace: "http://intf.mb.ivu.de/");

        Assert.Equal("69009", data.networkPointAreas[0].networkPointAreaKey.externalNumber1);
    }

    [Fact]
    public void GetFromFile_FileWithNamespaceAndClassWithNamespace_ReadsData()
    {
        var data = Reader.GetFromFile<TrafficNetworkWNS.TrafficNetwork>(
            path: GetPath("TrafficNetwork", "StandardTrafficNetworkExport_WNS.xml"),
            classNamespace: "http://intf.mb.ivu.de/");

        Assert.Equal("69009", data.networkPointAreas[0].networkPointAreaKey.externalNumber);
    }

    [Fact]
    public void GetFromFile_FileWithNamespaceAndClassWithoutNamespace_ReadsData()
    {
        var data = Reader.GetFromFile<TrafficNetworkONS.TrafficNetwork>(
            path: GetPath("TrafficNetwork", "StandardTrafficNetworkExport_WNS.xml"));

        Assert.Equal("69009", data.networkPointAreas[0].networkPointAreaKey.externalNumber);
    }

    [Fact]
    public void GetFromFile_FileWithoutNamespaceAndClassWithNamespace_ReadsData()
    {
        var data = Reader.GetFromFile<TrafficNetworkWNS.TrafficNetwork>(
            path: GetPath("TrafficNetwork", "StandardTrafficNetworkExport_ONS.xml"),
            classNamespace: "http://intf.mb.ivu.de/");

        Assert.Equal("69009", data.networkPointAreas[0].networkPointAreaKey.externalNumber);
    }

    [Fact]
    public void GetFromFile_FileWithoutNamespaceAndClassWithoutNamespace_ReadsData()
    {
        var data = Reader.GetFromFile<TrafficNetworkONS.TrafficNetwork>(
            path: GetPath("TrafficNetwork", "StandardTrafficNetworkExport_ONS.xml"));

        Assert.Equal("69009", data.networkPointAreas[0].networkPointAreaKey.externalNumber);
    }

    [Fact]
    public void GetFromFile_NeTExWithGmlNamespace_ReadsCompositeFrames()
    {
        var data = Reader.GetFromFile<NeTEx.Light.PublicationDeliveryStructure>(
            path: GetPath("NeTEx", "NOR_NOR-Line-8317_134_18-317_Korgen-Laiskardalen.xml"),
            classNamespace: "http://www.netex.org.uk/netex",
            additionalNamespaces: ["http://www.opengis.net/gml/3.2"]);

        Assert.True(data.DataObjects.CompositeFrame.Length > 0);
    }

    [Fact]
    public void GetFromFile_RailMLImportFile_ReadsRollingstock()
    {
        var data = Reader.GetFromFile<RailML2.RailML>(
            path: GetPath("railML", "Example_Import.xml"),
            classNamespace: "http://www.railml.org/schemas/2013");

        Assert.False(string.IsNullOrWhiteSpace(data.Rollingstock.Vehicles[0].Id));
    }

    [Fact]
    public void GetFromFile_RailMLTracksFile_ReadsOperationControlPoints()
    {
        var data = Reader.GetFromFile<RailML2.RailML>(
            path: GetPath("railML", "Example_Tracks.xml"),
            classNamespace: "http://www.railml.org/schemas/2013");

        Assert.False(string.IsNullOrWhiteSpace(data.Infrastructure.OperationControlPoints[0].Code));
    }

    #endregion Public Methods
}
