using MathForge.Numerics.Constants;
using System.Text;
using MathForge.Numerics.Exceptions;

namespace MathForge.Cryptography.Classical.Transposition;

/// <summary>Reorders the message by reading columns in key order.</summary>
public sealed class ColumnarTranspositionCipher : Cipher
{
    private readonly int[] _columnOrder;

    /// <summary>Encodes the supplied text as UTF-8 before constructing the key.</summary>
    public ColumnarTranspositionCipher(string key) : this(Encoding.UTF8.GetBytes(key)) { }

    /// <summary>Builds the transformation from the supplied key bytes.</summary>
    public ColumnarTranspositionCipher(ReadOnlySpan<byte> key)
    {
        MathGuard.ThrowIfTrue(key.IsEmpty, nameof(key), "Keyword must not be empty.");

        _columnOrder = CreateColumnOrder(key);
    }

    /// <summary>Encrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        MathGuard.ThrowIfLessThan(destination.Length, source.Length, nameof(destination), "Destination buffer is too small.");
        MathGuard.ThrowIfTrue(source.Overlaps(destination[..source.Length]), nameof(destination), "Buffer overlap is not supported.");
        
        var width = _columnOrder.Length;
        var offset = 0;

        foreach (var column in _columnOrder)
        {
            var height = GetColumnHeight(source.Length, width, column);

            for (var row = 0; row < height; row++)
            {
                var index = row * width + column;

                destination[offset++] = source[index];
            }
        }
    }

    /// <summary>Decrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        MathGuard.ThrowIfLessThan(destination.Length, source.Length, nameof(destination), "Destination buffer is too small.");
        MathGuard.ThrowIfTrue(source.Overlaps(destination[..source.Length]), nameof(destination), "Buffer overlap is not supported.");

        var width = _columnOrder.Length;
        var offset = 0;

        foreach (var column in _columnOrder)
        {
            var height = GetColumnHeight(source.Length, width, column);

            for (var row = 0; row < height; row++)
            {
                var index = row * width + column;

                destination[index] = source[offset++];
            }
        }
    }

    private static int GetColumnHeight(int length, int width, int column)
    {
        var rows = length / width;
        var remainder = length % width;

        return rows + (column < remainder ? 1 : 0);
    }

    private static int[] CreateColumnOrder(ReadOnlySpan<byte> key)
    {
        Span<int> counts = stackalloc int[Bits.Cardinality8];

        counts.Clear();

        foreach (var value in key)
            counts[value]++;

        var offset = 0;

        for (var i = 0; i < counts.Length; i++)
        {
            var count = counts[i];

            counts[i] = offset;
            offset += count;
        }

        var order = new int[key.Length];

        for (var i = 0; i < key.Length; i++)
        {
            var value = key[i];

            order[counts[value]++] = i;
        }

        return order;
    }
}