using MathForge.Random.Abstractions;

namespace MathForge.Random.Generators;

using System.Runtime.CompilerServices;

public sealed class SplitMix64 : Random64
{
	private const ulong Gamma = 0x9E3779B97F4A7C15UL;
	private const ulong Multiplier1 = 0xBF58476D1CE4E5B9UL;
	private const ulong Multiplier2 = 0x94D049BB133111EBUL;

	private ulong _state;

	public SplitMix64() : this(RandomSeed.Create()) { }
	
	public SplitMix64(ulong seed)
	{
		_state = seed;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		return Mix(unchecked(_state += Gamma));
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

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ulong Combine(ulong seed, ulong value)
	{
		return Mix(unchecked(seed + value + Gamma));
	}
}