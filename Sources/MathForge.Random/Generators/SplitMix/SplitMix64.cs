using MathForge.Random.Abstractions;
using System.Runtime.CompilerServices;
using MathForge.Hashing.Functions;

namespace MathForge.Random.Generators;


public sealed class SplitMix64 : Random64
{
	private const ulong Gamma = 0x9E3779B97F4A7C15UL;

	private ulong _state;

	public SplitMix64() : this(RandomSeed.Create64()) { }

	public SplitMix64(ulong seed)
	{
		_state = seed;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		return SplitMix64Hash.Mix(unchecked(_state += Gamma));
	}
}