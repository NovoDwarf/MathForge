using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using MathForge.Hashing.Abstractions;

namespace MathForge.Hashing.Functions;

/// <summary>Mixes words and byte sequences into a 64-bit noncryptographic hash.</summary>
public sealed class SplitMix64Hash : IHash64
{
	private const ulong Gamma = 0x9E3779B97F4A7C15UL;
	private const ulong Multiplier1 = 0xBF58476D1CE4E5B9UL;
	private const ulong Multiplier2 = 0x94D049BB133111EBUL;

	/// <summary>Gets the shared stateless instance.</summary>
	public static SplitMix64Hash Instance { get; } = new();

	/// <summary>Computes the hash of one numeric word.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ulong Hash(ulong value) 
		=> Mix(value);

	/// <summary>Hashes the supplied bytes in sequence, including any incomplete final word.</summary>
	public ulong Hash(ReadOnlySpan<byte> data)
	{
		var hash = Hash(unchecked((ulong)data.Length + Gamma));

		while (data.Length >= sizeof(ulong))
		{
			var value = BinaryPrimitives.ReadUInt64LittleEndian(data);

			hash = Combine(hash, value);
			data = data[sizeof(ulong)..];
		}

		if (data.IsEmpty) 
			return hash;
		
		ulong tail = 0;

		for (var i = 0; i < data.Length; i++) 
			tail |= (ulong)data[i] << (i * 8);

        return Combine(hash, tail);
    }
	
	/// <summary>Incorporates another word into the running hash.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ulong Combine(ulong seed, ulong value) 
		=> Mix(seed ^ Mix(unchecked(value + Gamma)));

	/// <summary>Applies the SplitMix finalizer to one word using wrapping arithmetic.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ulong Mix(ulong value)
	{
		unchecked
		{
			value = (value ^ (value >> 30)) * Multiplier1;
			value = (value ^ (value >> 27)) * Multiplier2;

			return value ^ (value >> 31);
		}
	}
}