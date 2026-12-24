using System.Xml.Serialization;

namespace LazyDataReader.Tests.Commons;

[XmlRoot("item")]
public class Item
{
    #region Public Properties

    public string? Name { get; set; }

    public decimal Value { get; set; }

    #endregion Public Properties
}
