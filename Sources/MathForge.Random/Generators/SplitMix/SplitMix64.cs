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

	/// <summary>Initializes SplitMix64 with a seed obtained from the system random source.</summary>
	public SplitMix64() : this(RandomSeed.Create64()) { }

	/// <summary>Initializes a reproducible SplitMix64 stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public SplitMix64(ulong seed)
	{
		_state = seed;
	}

	/// <summary>Returns the next unsigned 64-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64() 
		=> SplitMix64Hash.Mix(unchecked(_state += Gamma));

	/// <summary>Skips the specified number of native output values without returning them.</summary>
	/// <param name="steps">Number of native outputs to skip.</param>
	public void Advance(ulong steps)
		=> _state = unchecked(_state + steps * Gamma);
}
