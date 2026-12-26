using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using MathForge.Hashing.Abstractions;

namespace MathForge.Hashing.Functions;

/// <summary>Mixes words and byte sequences into a 32-bit noncryptographic hash.</summary>
public sealed class SplitMix32Hash : IHash32
{
	private const uint Gamma = 0x9E3779B9U;
	private const uint Multiplier1 = 0x21F0AAADU;
	private const uint Multiplier2 = 0x735A2D97U;

	/// <summary>Gets the shared stateless instance.</summary>
	public static SplitMix32Hash Instance { get; } = new();

	private SplitMix32Hash() { }

	/// <summary>Computes the hash of one numeric word.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint Hash(uint value) 
		=> Mix(value);

	/// <summary>Hashes the supplied bytes in sequence, including any incomplete final word.</summary>
	public uint Hash(ReadOnlySpan<byte> data)
	{
		var hash = Hash(unchecked((uint)data.Length + Gamma));

		while (data.Length >= sizeof(uint))
		{
			hash = Combine(hash, BinaryPrimitives.ReadUInt32LittleEndian(data));
			data = data[sizeof(uint)..];
		}

		if (data.IsEmpty)
			return hash;

		uint tail = 0;
		for (var i = 0; i < data.Length; i++)
			tail |= (uint)data[i] << (i * 8);

		return Combine(hash, tail);
	}

	/// <summary>Incorporates another word into the running hash.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint Combine(uint seed, uint value) 
		=> Mix(seed ^ Mix(unchecked(value + Gamma)));

	/// <summary>Applies the SplitMix finalizer to one word using wrapping arithmetic.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint Mix(uint value)
	{
		unchecked
		{
			value = (value ^ (value >> 16)) * Multiplier1;
			value = (value ^ (value >> 15)) * Multiplier2;

			return value ^ (value >> 15);
		}
	}
}