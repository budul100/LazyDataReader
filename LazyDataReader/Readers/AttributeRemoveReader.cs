using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LazyDataReader.Readers;

/// <summary>
/// Removes matches of the given patterns from each tag (markup from "&lt;" to the first "&gt;").
/// Text between the tags is passed through unchanged.
/// </summary>
internal sealed class AttributeRemoveReader(TextReader textReader, IEnumerable<string> removalPatterns)
    : TextReader
{
    #region Private Fields

    private const char CharTagClose = '>';
    private const char CharTagOpen = '<';
    private const int EndOfFile = -1;

    private readonly StringBuilder chunk = new();
    private readonly Regex[] regexes = removalPatterns
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Select(n => new Regex(n, RegexOptions.CultureInvariant))
            .ToArray();

    private string current = string.Empty;
    private int? pending;
    private int position;

    #endregion Private Fields

    #region Public Methods

    public override int Peek()
    {
        return EnsureCurrent()
            ? current[position]
            : EndOfFile;
    }

    public override int Read()
    {
        if (!EnsureCurrent())
        {
            return EndOfFile;
        }

        var result = current[position];

        position++;

        return result;
    }

    public override int Read(char[] buffer, int index, int count)
    {
        ArgumentNullException.ThrowIfNull(buffer);

        return Read(buffer.AsSpan(index, count));
    }

    public override int Read(Span<char> buffer)
    {
        var result = 0;

        while (result < buffer.Length && EnsureCurrent())
        {
            var length = Math.Min(
                val1: buffer.Length - result,
                val2: current.Length - position);

            current.AsSpan(position, length).CopyTo(buffer[result..]);

            position += length;
            result += length;
        }

        return result;
    }

    #endregion Public Methods

    #region Private Methods

    private bool EnsureCurrent()
    {
        // A removed tag leads to an empty chunk, so continue until there is content or the end
        while (position >= current.Length)
        {
            if (!ReadChunk())
            {
                return false;
            }
        }

        return true;
    }

    private bool ReadChunk()
    {
        int first;

        if (pending.HasValue)
        {
            first = pending.Value;
            pending = null;
        }
        else
        {
            first = textReader.Read();
        }

        if (first == EndOfFile)
        {
            return false;
        }

        var isTag = first == CharTagOpen;

        chunk.Clear();
        chunk.Append((char)first);

        while (true)
        {
            var next = textReader.Read();

            if (next == EndOfFile)
            {
                break;
            }

            if (isTag)
            {
                chunk.Append((char)next);

                if (next == CharTagClose)
                {
                    break;
                }
            }
            else if (next == CharTagOpen)
            {
                pending = next;

                break;
            }
            else
            {
                chunk.Append((char)next);
            }
        }

        var text = chunk.ToString();

        if (isTag)
        {
            foreach (var regex in regexes)
            {
                text = regex.Replace(
                    input: text,
                    replacement: string.Empty);
            }
        }

        current = text;
        position = 0;

        return true;
    }

    #endregion Private Methods
}
