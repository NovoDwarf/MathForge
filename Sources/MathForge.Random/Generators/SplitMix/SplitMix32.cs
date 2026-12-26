using System.Runtime.CompilerServices;
using MathForge.Hashing.Functions;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.SplitMix;

/// <summary>
/// A 32-bit adaptation of the SplitMix pseudo-random number generator with a 32-bit state.
/// </summary>
/// <remarks>
/// Based on the SplitMix algorithm described in <see href="https://doi.org/10.1145/2660193.2660195">Fast Splittable Pseudorandom Number Generators</see>.
/// Uses <see cref="SplitMix32Hash"/> as its output mixing function.
/// The generator has a period of 2^32.
/// </remarks>
public sealed class SplitMix32 : Random32, IAdvanceableRandom
{
	private const uint Gamma = 0x9E3779B9U;

	private uint _state;

	/// <summary>Initializes SplitMix32 with a seed obtained from the system random source.</summary>
	public SplitMix32() : this(RandomSeed.Create32()) { }

	/// <summary>Initializes a reproducible SplitMix32 stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public SplitMix32(uint seed)
	{
		_state = seed;
	}

	/// <summary>Returns the next unsigned 32-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override uint NextUInt32() 
		=> SplitMix32Hash.Mix(unchecked(_state += Gamma));

	/// <summary>Skips the specified number of native output values without returning them.</summary>
	/// <param name="steps">Number of native outputs to skip.</param>
	public void Advance(ulong steps)
		=> _state = unchecked(_state + (uint)steps * Gamma);
}
