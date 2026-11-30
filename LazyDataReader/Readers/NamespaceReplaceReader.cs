using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace LazyDataReader.Readers;

internal sealed class NamespaceReplaceReader
    : XmlTextReader
{
    #region Private Fields

    private readonly HashSet<string> additionalNamespaces;
    private readonly string? classNamespace;

    #endregion Private Fields

    #region Public Constructors

    public NamespaceReplaceReader(TextReader reader, string? classNamespace, IEnumerable<string>? additionalNamespaces)
        : base(reader)
    {
        this.classNamespace = classNamespace;

        // Copied once, the namespace is requested several times per node
        this.additionalNamespaces = new HashSet<string>(
            collection: additionalNamespaces ?? [],
            comparer: StringComparer.Ordinal);

        // Files are not trusted: no entity expansion, no external resources
        DtdProcessing = DtdProcessing.Ignore;
        XmlResolver = null;
    }

    #endregion Public Constructors

    #region Public Properties

    public override string BaseURI => classNamespace ?? string.Empty;

    public override string NamespaceURI => GetNamespaceUri();

    #endregion Public Properties

    #region Private Methods

    private string GetNamespaceUri()
    {
        var original = base.NamespaceURI;

        if (additionalNamespaces.Contains(original))
        {
            return original;
        }
        else if (NodeType != XmlNodeType.Attribute
            && !string.IsNullOrWhiteSpace(classNamespace))
        {
            return classNamespace;
        }

        return string.Empty;
    }

    #endregion Private Methods
}
