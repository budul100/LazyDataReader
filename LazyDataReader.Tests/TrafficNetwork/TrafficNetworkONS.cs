// Generated schema classes, nullable annotations are not applicable
#nullable disable

namespace TrafficNetworkONS;

[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.7.3081.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class NetworkPointArea
{
    #region Private Fields

    private string descriptionField;
    private NetworkPointAreaKey networkPointAreaKeyField;
    private Validity validityField;

    #endregion Private Fields

    #region Public Properties

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("description")]
    public string Description
    {
        get
        {
            return this.descriptionField;
        }
        set
        {
            this.descriptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("networkPointAreaKey")]
    public NetworkPointAreaKey NetworkPointAreaKey
    {
        get
        {
            return this.networkPointAreaKeyField;
        }
        set
        {
            this.networkPointAreaKeyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("validity")]
    public Validity Validity
    {
        get
        {
            return this.validityField;
        }
        set
        {
            this.validityField = value;
        }
    }

    #endregion Public Properties
}

[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.7.3081.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class NetworkPointAreaKey
{
    #region Private Fields

    private string abbreviationField;

    private string divisionAbbreviationField;
    private string externalNumberField;

    private string typeField;

    #endregion Private Fields

    #region Public Properties

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("abbreviation")]
    public string Abbreviation
    {
        get
        {
            return this.abbreviationField;
        }
        set
        {
            this.abbreviationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("divisionAbbreviation")]
    public string DivisionAbbreviation
    {
        get
        {
            return this.divisionAbbreviationField;
        }
        set
        {
            this.divisionAbbreviationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("externalNumber")]
    public string ExternalNumber
    {
        get
        {
            return this.externalNumberField;
        }
        set
        {
            this.externalNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("type")]
    public string Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    #endregion Public Properties
}

[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.7.3081.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlRootAttribute("trafficNetwork", IsNullable = true)]
public partial class TrafficNetwork
{
    #region Private Fields

    private NetworkPointArea[] networkPointAreasField;

    #endregion Private Fields

    #region Public Properties

    /// <remarks/>
    [System.Xml.Serialization.XmlArray("networkPointAreas")]
    [System.Xml.Serialization.XmlArrayItemAttribute("networkPointArea", IsNullable = false)]
    public NetworkPointArea[] NetworkPointAreas
    {
        get
        {
            return this.networkPointAreasField;
        }
        set
        {
            this.networkPointAreasField = value;
        }
    }

    #endregion Public Properties
}

[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.7.3081.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class Validity
{
    #region Private Fields

    private System.DateTime fromDateField;

    private bool fromDateFieldSpecified;

    private System.DateTime toDateField;

    private bool toDateFieldSpecified;

    private string validityNameField;

    #endregion Private Fields

    #region Public Properties

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("fromDate", DataType = "date")]
    public System.DateTime FromDate
    {
        get
        {
            return this.fromDateField;
        }
        set
        {
            this.fromDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool FromDateSpecified
    {
        get
        {
            return this.fromDateFieldSpecified;
        }
        set
        {
            this.fromDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("toDate", DataType = "date")]
    public System.DateTime ToDate
    {
        get
        {
            return this.toDateField;
        }
        set
        {
            this.toDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ToDateSpecified
    {
        get
        {
            return this.toDateFieldSpecified;
        }
        set
        {
            this.toDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("validityName")]
    public string ValidityName
    {
        get
        {
            return this.validityNameField;
        }
        set
        {
            this.validityNameField = value;
        }
    }

    #endregion Public Properties
}
