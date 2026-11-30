using System;
using System.IO;
using LazyDataReader;
using LazyDataReaderTests.Commons;
using Xunit;

namespace LazyDataReaderTests;

public class ReaderTests
    : Base
{
    #region Public Methods

    [Fact]
    public void GetFromFile_MissingFile_ThrowsFileNotFoundException()
    {
        var path = GetPath("Missing", "Missing.xml");

        Assert.Throws<FileNotFoundException>(() => Reader.GetFromFile<Item>(path: path));
    }

    [Fact]
    public void GetFromFile_NullPath_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Reader.GetFromFile<Item>(path: null!));
    }

    [Fact]
    public void GetFromText_DocTypeWithInternalSubset_ReadsData()
    {
        var data = Reader.GetFromText<Item>(
            text: "<?xml version=\"1.0\"?><!DOCTYPE item [<!ENTITY unused \"x\">]><item><Name>a</Name><Value>1</Value></item>");

        Assert.Equal("a", data.Name);
    }

    [Fact]
    public void GetFromText_InvalidXml_ThrowsInvalidDataExceptionWithoutText()
    {
        var exception = Assert.Throws<InvalidDataException>(() => Reader.GetFromText<Item>(text: "<broken"));

        Assert.DoesNotContain("broken", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GetFromText_NullText_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Reader.GetFromText<Item>(text: null!));
    }

    [Fact]
    public void GetFromText_ValidXml_ReadsData()
    {
        var data = Reader.GetFromText<Item>(
            text: "<item><Name>a</Name><Value>1</Value></item>");

        Assert.Equal("a", data.Name);
    }

    #endregion Public Methods
}
