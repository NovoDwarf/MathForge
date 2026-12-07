using System.Runtime.CompilerServices;
using MathForge.Hashing.Abstractions;

namespace MathForge.Hashing.Functions;

public sealed class SplitMix32Hash : IHash32
{
	private const uint Gamma = 0x9E3779B9U;
	private const uint Multiplier1 = 0x21F0AAADU;
	private const uint Multiplier2 = 0x735A2D97U;

	public static SplitMix32Hash Instance { get; } = new();

	private SplitMix32Hash() { }

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint Hash(uint value)
	{
		return Mix(value);
	}

	public uint Hash(ReadOnlySpan<byte> data)
	{
		throw new NotImplementedException(); // TODO: implement this
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint Combine(uint seed, uint value)
	{
		return Mix(seed ^ Mix(unchecked(value + Gamma)));
	}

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