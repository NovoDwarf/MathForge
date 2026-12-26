using MathForge.Buffers.Transformers;
using MathForge.Cryptography.Classical.Monoalphabetic.Operations;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Cryptography.Classical.Monoalphabetic;

/// <summary>Applies an invertible affine substitution to each byte.</summary>
public sealed class AffineCipher : Cipher
{
	private readonly byte _a;
	private readonly byte _b;

	private readonly byte _inverseA;
	private readonly byte _inverseB;

	/// <summary>Sets the multiplier and offset of the affine byte mapping.</summary>
	public AffineCipher(int a, int b)
	{
		MathGuard.ThrowIfZero(a & 1, nameof(a), "Multiplier must be odd.");

		_a = (byte)(a & Bits.Mask8);
		_b = (byte)(b & Bits.Mask8);

		_inverseA = FindModularInverse(_a);
		_inverseB = (byte)((-_inverseA * _b) & Bits.Mask8);
	}

	/// <summary>Encrypts the input bytes into the caller-provided destination buffer.</summary>
	/// <param name="source">Input bytes to transform.</param>
	/// <param name="destination">Writable buffer sized for the transformed message.</param>
	public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination)
	{
		SimdByteTransformer<AffineOperation>.Transform(source, destination, _a, _b);
	}

	/// <summary>Decrypts the input bytes into the caller-provided destination buffer.</summary>
	/// <param name="source">Input bytes to transform.</param>
	/// <param name="destination">Writable buffer sized for the transformed message.</param>
	public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
	{
		SimdByteTransformer<AffineOperation>.Transform(
			source, destination, _inverseA, _inverseB);
	}

	private static byte FindModularInverse(byte value)
	{
		for (var i = 1; i < Bits.Cardinality8; i += 2)
		{
			if (((value * i) & Bits.Mask8) == 1)
				return (byte)i;
		}

		throw new InvalidOperationException("Modular inverse does not exist.");
	}
}