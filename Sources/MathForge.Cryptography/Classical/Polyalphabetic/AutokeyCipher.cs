using System.Text;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Cryptography.Classical.Polyalphabetic;

/// <summary>Extends the initial key with message data for a position-dependent substitution.</summary>
public sealed class AutokeyCipher : Cipher
{
    private readonly byte[] _key;

    /// <summary>Encodes the supplied text as UTF-8 before constructing the key.</summary>
    public AutokeyCipher(string key) : this(Encoding.UTF8.GetBytes(key)) { }

    /// <summary>Builds the transformation from the supplied key bytes.</summary>
    public AutokeyCipher(ReadOnlySpan<byte> key)
    {
        MathGuard.ThrowIfTrue(key.IsEmpty, nameof(key), "Keyword must not be empty.");
        
        _key = [.. key];
    }

    /// <summary>Encrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        MathGuard.ThrowIfLessThan(destination.Length, source.Length, nameof(destination), "Destination buffer is too small.");
        MathGuard.ThrowIfTrue(source.Overlaps(destination[..source.Length], out var offset) && offset != 0, nameof(destination), "Partial buffer overlap is not supported.");

        destination = destination[..source.Length];

        var keyLength = _key.Length;

        for (var i = source.Length - 1; i >= 0; i--)
        {
            var key = i < keyLength
                ? _key[i]
                : source[i - keyLength];

            destination[i] = (byte)(
                (source[i] + key) & Bits.Mask8);
        }
    }

    /// <summary>Decrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        MathGuard.ThrowIfLessThan(destination.Length, source.Length, nameof(destination), "Destination buffer is too small.");
        MathGuard.ThrowIfTrue(source.Overlaps(destination[..source.Length], out var offset) && offset != 0, nameof(destination), "Partial buffer overlap is not supported.");

        destination = destination[..source.Length];

        var keyLength = _key.Length;

        for (var i = 0; i < source.Length; i++)
        {
            var key = i < keyLength
                ? _key[i]
                : destination[i - keyLength];

            destination[i] = (byte)((source[i] - key) & Bits.Mask8);
        }
    }
    
}