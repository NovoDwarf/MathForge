using System.Runtime.CompilerServices;
using MathForge.Hashing.Functions;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.SplitMix;

/// <summary>
/// A 64-bit SplitMix pseudo-random number generator with a 64-bit state.
/// </summary>
/// <remarks>
/// Based on the SplitMix algorithm by Guy L. Steele Jr., Doug Lea and Christine H. Flood.
/// Uses <see cref="SplitMix64Hash"/> as its output mixing function.
/// The generator has a period of 2^64.
/// </remarks>
/// <seealso href="https://prng.di.unimi.it/splitmix64.c"/>
/// <seealso href="https://doi.org/10.1145/2660193.2660195"/>
public sealed class SplitMix64 : Random64, IAdvanceableRandom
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
		=> SplitMix64Hash.Mix(unchecked(_state += Gamma));

	public void Advance(ulong steps)
		=> _state = unchecked(_state + steps * Gamma);
}
