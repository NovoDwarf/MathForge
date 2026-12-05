using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using MathForge.Hashing.Abstractions;

namespace MathForge.Hashing.Functions;

public sealed class SplitMix64Hash : IHash64
{
	private const ulong Gamma = 0x9E3779B97F4A7C15UL;
	private const ulong Multiplier1 = 0xBF58476D1CE4E5B9UL;
	private const ulong Multiplier2 = 0x94D049BB133111EBUL;

	public static SplitMix64Hash Instance { get; } = new();

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ulong Hash(ulong value)
	{
		return Mix(value);
	}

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
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ulong Combine(ulong seed, ulong value)
	{
		return Mix(seed ^ Mix(unchecked(value + Gamma)));
	}
	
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