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

	public SplitMix32() : this(RandomSeed.Create32()) { }

	public SplitMix32(uint seed)
	{
		_state = seed;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override uint NextUInt32() 
		=> SplitMix32Hash.Mix(unchecked(_state += Gamma));

	public void Advance(ulong steps)
		=> _state = unchecked(_state + (uint)steps * Gamma);
}
