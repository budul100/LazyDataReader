using System;
using System.Linq;
using System.Text;
using UtfUnknown;

namespace LazyDataReader.Extensions;

internal static class FileExtensions
{
    #region Public Methods

    public static Encoding GetEncoding(this string path)
    {
        ArgumentNullException.ThrowIfNull(path);

        // Legacy code pages (e.g. Windows-1252) are only available on .NET with this provider
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        var detection = CharsetDetector.DetectFromFile(path);

        var result = detection.Detected?.Encoding
            ?? detection.Details
                .Where(d => d.Encoding is not null)
                .OrderByDescending(d => d.Confidence)
                .Select(d => d.Encoding)
                .FirstOrDefault()
            ?? Encoding.UTF8;

        return result;
    }

    #endregion Public Methods
}
