using System.IO;
using System.Text;
using LazyDataReader;
using LazyDataReaderTests.Commons;
using Xunit;

namespace LazyDataReaderTests;

public class EncodingTests
    : Base
{
    #region Public Methods

    [Fact]
    public void GetFromFile_ExplicitLatin1Encoding_ReadsUmlauts()
    {
        var path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, "<item><Name>Müller</Name><Value>1</Value></item>", Encoding.Latin1);

            var data = Reader.GetFromFile<Item>(
                path: path,
                encoding: Encoding.Latin1);

            Assert.Equal("Müller", data.Name);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void GetFromFile_ExplicitUtf8Encoding_ReadsDegreeSign()
    {
        var data = Reader.GetFromFile<RailML2.RailML>(
            path: GetPath("railML", "Example_Abbreviations.xml"),
            encoding: Encoding.UTF8,
            classNamespace: "http://www.railml.org/schemas/2013");

        Assert.Equal("2°VA", data.Infrastructure.OperationControlPoints[6].Abbrevation);
    }

    [Fact]
    public void GetFromFile_Utf8FileWithBomWithoutEncodingParameter_DetectsEncoding()
    {
        var path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, "<item><Name>Müller</Name><Value>1</Value></item>", new UTF8Encoding(true));

            var data = Reader.GetFromFile<Item>(path: path);

            Assert.Equal("Müller", data.Name);
        }
        finally
        {
            File.Delete(path);
        }
    }

    #endregion Public Methods
}
