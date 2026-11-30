using System;
using System.IO;

namespace LazyDataReader.Readers;

/// <summary>
/// Replaces each comma that has a digit directly before and after it with a dot.
/// </summary>
internal sealed class CommaReplaceReader(TextReader textReader)
    : TextReader
{
    #region Private Fields

    private const int BufferSize = 4096;
    private const int EndOfFile = -1;

    private readonly char[] result = new char[BufferSize + 1];
    private readonly char[] source = new char[BufferSize];

    private bool isEnd;
    private bool isHeldComma;
    private bool isPreviousDigit;
    private int position;
    private int resultLength;

    #endregion Private Fields

    #region Public Methods

    public override int Peek()
    {
        return EnsureResult()
            ? result[position]
            : EndOfFile;
    }

    public override int Read()
    {
        if (!EnsureResult())
        {
            return EndOfFile;
        }

        var character = result[position];

        position++;

        return character;
    }

    public override int Read(char[] buffer, int index, int count)
    {
        ArgumentNullException.ThrowIfNull(buffer);

        return Read(buffer.AsSpan(index, count));
    }

    public override int Read(Span<char> buffer)
    {
        var count = 0;

        while (count < buffer.Length && EnsureResult())
        {
            var length = Math.Min(
                val1: buffer.Length - count,
                val2: resultLength - position);

            result.AsSpan(position, length).CopyTo(buffer[count..]);

            position += length;
            count += length;
        }

        return count;
    }

    #endregion Public Methods

    #region Private Methods

    private static bool IsDigit(char character)
    {
        return character >= '0' && character <= '9';
    }

    private bool EnsureResult()
    {
        if (position < resultLength)
        {
            return true;
        }

        if (isEnd)
        {
            return false;
        }

        FillResult();

        return position < resultLength;
    }

    private void FillResult()
    {
        position = 0;
        resultLength = 0;

        while (resultLength == 0 && !isEnd)
        {
            var count = textReader.Read(source, 0, source.Length);

            if (count == 0)
            {
                isEnd = true;

                // A comma at the very end has no digit behind it
                if (isHeldComma)
                {
                    result[resultLength++] = ',';
                    isHeldComma = false;
                }
            }
            else
            {
                for (var index = 0; index < count; index++)
                {
                    Process(source[index]);
                }
            }
        }
    }

    private void Process(char character)
    {
        // The decision for a comma needs the following character, so it is held back until then
        if (isHeldComma)
        {
            result[resultLength++] = IsDigit(character)
                ? '.'
                : ',';

            isHeldComma = false;
        }

        if (character == ',' && isPreviousDigit)
        {
            isHeldComma = true;
        }
        else
        {
            result[resultLength++] = character;
        }

        isPreviousDigit = IsDigit(character);
    }

    #endregion Private Methods
}
