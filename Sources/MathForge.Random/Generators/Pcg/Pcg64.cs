using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Pcg;

/// <summary>
/// Melissa E. O'Neill's PCG64 pseudo-random number generator with a 128-bit state and 64-bit output.
/// </summary>
/// <remarks>
/// Uses a linear congruential generator with the XSL-RR output permutation.
/// Supports independent stream selection and logarithmic state advancement.
/// This generator is not intended for cryptographic applications.
/// </remarks>
/// <seealso href="https://www.pcg-random.org/"/>
/// <seealso href="https://bashtage.github.io/randomgen/bit_generators/pcg64.html"/>
public sealed class Pcg64 : Random64, IAdvanceableRandom<UInt128>
{
	private static readonly UInt128 Multiplier = new(0x2360ED051FC65DA4UL, 0x4385DF649FCCF645UL);
	private static readonly UInt128 DefaultStream = 54;

	private const int XorShift = 64;
	private const int RotationShift = 122;

	private readonly UInt128 _increment;
	private UInt128 _state;

	/// <summary>Initializes Pcg64 with a seed obtained from the system random source.</summary>
	public Pcg64() : this(RandomSeed.Create128()) { }

	/// <summary>Initializes a reproducible Pcg64 stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public Pcg64(UInt128 seed) : this(seed, DefaultStream) { }

	/// <summary>Initializes a reproducible Pcg64 stream from the supplied seed and stream selector.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	/// <param name="stream">Sequence selector for independent generator state.</param>
	public Pcg64(UInt128 seed, UInt128 stream)
	{
		unchecked
		{
			_increment = (stream << 1) | 1;

			_state = 0;
			NextUInt64();

			_state += seed;
			NextUInt64();
		}
	}

	/// <summary>Returns the next unsigned 64-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var state = _state;

			_state = state * Multiplier + _increment;

			var result = (ulong)(state ^ (state >> XorShift));
			var rotation = (int)(state >> RotationShift);

			return BitOperations.RotateRight(result, rotation);
		}
	}
	
	/// <summary>Skips the specified number of native output values without returning them.</summary>
	/// <param name="steps">Number of native outputs to skip.</param>
	public void Advance(UInt128 steps)
	{
		unchecked
		{
			var currentMultiplier = Multiplier;
			var currentIncrement = _increment;

			UInt128 accumulatedMultiplier = 1;
			UInt128 accumulatedIncrement = 0;

			while (steps != 0)
			{
				if ((steps & 1) != 0)
				{
					accumulatedMultiplier *= currentMultiplier;
					accumulatedIncrement = accumulatedIncrement * currentMultiplier + currentIncrement;
				}

				currentIncrement *= currentMultiplier + 1;
				currentMultiplier *= currentMultiplier;

				steps >>= 1;
			}

			_state = accumulatedMultiplier * _state + accumulatedIncrement;
		}
	}
}