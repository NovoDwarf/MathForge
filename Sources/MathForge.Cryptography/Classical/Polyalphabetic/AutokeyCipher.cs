using System.Text;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Cryptography.Classical.Polyalphabetic;

public sealed class AutokeyCipher : Cipher
{
    private readonly byte[] _key;

    public AutokeyCipher(string key) : this(Encoding.UTF8.GetBytes(key)) { }

    public AutokeyCipher(ReadOnlySpan<byte> key)
    {
        MathArgumentException.ThrowIfTrue(key.IsEmpty, nameof(key), "Keyword must not be empty.");
        
        _key = [.. key];
    }

    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        MathArgumentException.ThrowIfLessThan(destination.Length, source.Length, nameof(destination), "Destination buffer is too small.");
        MathArgumentException.ThrowIfTrue(source.Overlaps(destination[..source.Length], out var offset) && offset != 0, nameof(destination), "Partial buffer overlap is not supported.");

        destination = destination[..source.Length];

        var keyLength = _key.Length;

        for (var i = source.Length - 1; i >= 0; i--)
        {
            var key = i < keyLength
                ? _key[i]
                : source[i - keyLength];

            destination[i] = (byte)(
                (source[i] + key) & BitConstants.Mask8);
        }
    }

    public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        MathArgumentException.ThrowIfLessThan(destination.Length, source.Length, nameof(destination), "Destination buffer is too small.");
        MathArgumentException.ThrowIfTrue(source.Overlaps(destination[..source.Length], out var offset) && offset != 0, nameof(destination), "Partial buffer overlap is not supported.");

        destination = destination[..source.Length];

        var keyLength = _key.Length;

        for (var i = 0; i < source.Length; i++)
        {
            var key = i < keyLength
                ? _key[i]
                : destination[i - keyLength];

            destination[i] = (byte)((source[i] - key) & BitConstants.Mask8);
        }
    }
    
}