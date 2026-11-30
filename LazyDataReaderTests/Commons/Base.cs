using System;
using System.IO;

namespace LazyDataReaderTests.Commons
{
    public abstract class Base
    {
        #region Protected Methods

        protected static string GetPath(params string[] segments)
        {
            var parts = new string[segments.Length + 1];
            parts[0] = AppContext.BaseDirectory;
            segments.CopyTo(parts, 1);

            return Path.Combine(parts);
        }

        #endregion Protected Methods
    }
}
