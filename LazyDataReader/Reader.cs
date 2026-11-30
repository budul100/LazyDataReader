using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using LazyDataReader.Extensions;
using LazyDataReader.Readers;

namespace LazyDataReader;

/// <summary>
/// Deserializes XML files and texts with <see cref="XmlSerializer"/> while ignoring or replacing
/// namespaces, removing unwanted markup and replacing decimal commas.
/// </summary>
public static class Reader
{
    #region Public Methods

    /// <summary>
    /// Reads an object of type <typeparamref name="T"/> from an XML file.
    /// </summary>
    /// <typeparam name="T">The type to deserialize.</typeparam>
    /// <param name="path">The path of the XML file.</param>
    /// <param name="replaceCommaInNumbers">Replaces each comma between two digits with a dot.</param>
    /// <param name="encoding">The encoding of the file. It is detected automatically if omitted.</param>
    /// <param name="classNamespace">The namespace of the target type. All elements are read as if they were in this namespace.</param>
    /// <param name="additionalNamespaces">Namespaces of the file that are kept unchanged.</param>
    /// <param name="removalPatterns">Regular expressions whose matches are removed from each tag before deserialization.</param>
    /// <returns>The deserialized object.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    /// <exception cref="InvalidDataException">The file cannot be read or deserialized.</exception>
    public static T GetFromFile<T>(string path, bool replaceCommaInNumbers = false, Encoding? encoding = default,
        string? classNamespace = default, IEnumerable<string>? additionalNamespaces = default,
        IEnumerable<string>? removalPatterns = default)
        where T : class
    {
        return GetDataFromFile<T>(
            path: path,
            encoding: encoding,
            classNamespace: classNamespace,
            additionalNamespaces: additionalNamespaces,
            removalPatterns: removalPatterns,
            replaceCommaInNumbers: replaceCommaInNumbers);
    }

    /// <summary>
    /// Reads an object of type <typeparamref name="T"/> from an XML file.
    /// </summary>
    /// <typeparam name="T">The type to deserialize.</typeparam>
    /// <param name="path">The path of the XML file.</param>
    /// <param name="replaceCommaInNumbers">Replaces each comma between two digits with a dot.</param>
    /// <param name="encoding">The encoding of the file. It is detected automatically if omitted.</param>
    /// <param name="classNamespace">The namespace of the target type. All elements are read as if they were in this namespace.</param>
    /// <param name="additionalNamespaces">Namespaces of the file that are kept unchanged.</param>
    /// <param name="removalPatterns">Regular expressions whose matches are removed from each tag before deserialization.</param>
    /// <returns>The deserialized object.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    /// <exception cref="InvalidDataException">The file cannot be read or deserialized.</exception>
    public static T GetFromFile<T>(string path, bool replaceCommaInNumbers = false, Encoding? encoding = default,
        string? classNamespace = default, string[]? additionalNamespaces = default, params string[]? removalPatterns)
        where T : class
    {
        return GetDataFromFile<T>(
            path: path,
            encoding: encoding,
            classNamespace: classNamespace,
            additionalNamespaces: additionalNamespaces,
            removalPatterns: removalPatterns,
            replaceCommaInNumbers: replaceCommaInNumbers);
    }

    /// <summary>
    /// Reads an object of type <typeparamref name="T"/> from an XML text.
    /// </summary>
    /// <typeparam name="T">The type to deserialize.</typeparam>
    /// <param name="text">The XML text.</param>
    /// <param name="replaceCommaInNumbers">Replaces each comma between two digits with a dot.</param>
    /// <param name="classNamespace">The namespace of the target type. All elements are read as if they were in this namespace.</param>
    /// <param name="additionalNamespaces">Namespaces of the text that are kept unchanged.</param>
    /// <param name="removalPatterns">Regular expressions whose matches are removed from each tag before deserialization.</param>
    /// <returns>The deserialized object.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidDataException">The text cannot be read or deserialized.</exception>
    public static T GetFromText<T>(string text, bool replaceCommaInNumbers = false, string? classNamespace = default,
        IEnumerable<string>? additionalNamespaces = default, IEnumerable<string>? removalPatterns = default)
        where T : class
    {
        return GetDataFromText<T>(
            text: text,
            classNamespace: classNamespace,
            additionalNamespaces: additionalNamespaces,
            removalPatterns: removalPatterns,
            replaceCommaInNumbers: replaceCommaInNumbers);
    }

    /// <summary>
    /// Reads an object of type <typeparamref name="T"/> from an XML text.
    /// </summary>
    /// <typeparam name="T">The type to deserialize.</typeparam>
    /// <param name="text">The XML text.</param>
    /// <param name="replaceCommaInNumbers">Replaces each comma between two digits with a dot.</param>
    /// <param name="classNamespace">The namespace of the target type. All elements are read as if they were in this namespace.</param>
    /// <param name="additionalNamespaces">Namespaces of the text that are kept unchanged.</param>
    /// <param name="removalPatterns">Regular expressions whose matches are removed from each tag before deserialization.</param>
    /// <returns>The deserialized object.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidDataException">The text cannot be read or deserialized.</exception>
    public static T GetFromText<T>(string text, bool replaceCommaInNumbers = false, string? classNamespace = default,
        IEnumerable<string>? additionalNamespaces = default, params string[]? removalPatterns)
        where T : class
    {
        return GetDataFromText<T>(
            text: text,
            classNamespace: classNamespace,
            additionalNamespaces: additionalNamespaces,
            removalPatterns: removalPatterns,
            replaceCommaInNumbers: replaceCommaInNumbers);
    }

    #endregion Public Methods

    #region Private Methods

    private static TextReader GetAdditionalReaders(TextReader textReader, IEnumerable<string>? removalPatterns,
        bool replaceCommaInNumbers)
    {
        var result = textReader;

        if (replaceCommaInNumbers)
        {
            result = new CommaReplaceReader(result);
        }

        var patterns = removalPatterns?
            .Where(n => !string.IsNullOrWhiteSpace(n)).ToArray();

        if (patterns?.Length > 0)
        {
            result = new AttributeRemoveReader(
                textReader: result,
                removalPatterns: patterns);
        }

        return result;
    }

    private static T GetData<T>(TextReader textReader, string? classNamespace,
        IEnumerable<string>? additionalNamespaces, IEnumerable<string>? removalPatterns, bool replaceCommaInNumbers)
        where T : class
    {
        var serializer = new XmlSerializer(typeof(T));

        using var replaceReader = GetAdditionalReaders(
            textReader: textReader,
            removalPatterns: removalPatterns,
            replaceCommaInNumbers: replaceCommaInNumbers);

        using var xmlReader = new NamespaceReplaceReader(
            reader: replaceReader,
            classNamespace: classNamespace,
            additionalNamespaces: additionalNamespaces);

        var data = serializer.Deserialize(xmlReader);

        if (data is not T result)
        {
            throw new InvalidDataException($"The content cannot be read as '{typeof(T).Name}'.");
        }

        return result;
    }

    private static T GetDataFromFile<T>(string path, Encoding? encoding, string? classNamespace,
        IEnumerable<string>? additionalNamespaces, IEnumerable<string>? removalPatterns, bool replaceCommaInNumbers)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(path);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                message: $"The file '{path}' does not exist.",
                fileName: path);
        }

        try
        {
            encoding ??= path.GetEncoding();

            using var textReader = new StreamReader(
                path: path,
                encoding: encoding);

            return GetData<T>(
                textReader: textReader,
                classNamespace: classNamespace,
                additionalNamespaces: additionalNamespaces,
                removalPatterns: removalPatterns,
                replaceCommaInNumbers: replaceCommaInNumbers);
        }
        catch (Exception exception)
        {
            throw new InvalidDataException(
                message: $"The file '{path}' cannot be read.",
                innerException: exception);
        }
    }

    private static T GetDataFromText<T>(string text, string? classNamespace,
        IEnumerable<string>? additionalNamespaces, IEnumerable<string>? removalPatterns, bool replaceCommaInNumbers)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(text);

        try
        {
            using var textReader = new StringReader(text);

            return GetData<T>(
                textReader: textReader,
                classNamespace: classNamespace,
                additionalNamespaces: additionalNamespaces,
                removalPatterns: removalPatterns,
                replaceCommaInNumbers: replaceCommaInNumbers);
        }
        catch (Exception exception)
        {
            throw new InvalidDataException(
                message: "The text cannot be read.",
                innerException: exception);
        }
    }

    #endregion Private Methods
}
