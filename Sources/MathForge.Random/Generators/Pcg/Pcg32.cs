using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Pcg;

/// <summary>
/// Melissa E. O'Neill's PCG32 pseudo-random number generator with a 64-bit state and 32-bit output.
/// </summary>
/// <remarks>
/// Uses a linear congruential generator with the XSH-RR output permutation.
/// Supports independent stream selection and logarithmic state advancement.
/// This generator is not intended for cryptographic applications.
/// </remarks>
/// <seealso href="https://www.pcg-random.org/"/>
public sealed class Pcg32 : Random32, IAdvanceableRandom
{
	private const ulong Multiplier = 6364136223846793005UL;
	private const ulong DefaultStream = 54UL;

	private const int XorShift = 18;
	private const int OutputShift = 27;
	private const int RotationShift = 59;

	private readonly ulong _increment;
	private ulong _state;

	public Pcg32() : this(RandomSeed.Create64()) { }

	public Pcg32(ulong seed, ulong stream = DefaultStream)
	{
		unchecked
		{
			_increment = (stream << 1) | 1UL;

			_state = 0;
			NextUInt32();

			_state += seed;
			NextUInt32();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override uint NextUInt32()
	{
		unchecked
		{
			var state = _state;

			_state = state * Multiplier + _increment;

			var result = (uint)((state ^ (state >> XorShift)) >> OutputShift);
			var rotation = (int)(state >> RotationShift);

			return BitOperations.RotateRight(result, rotation);
		}
	}
	
	public void Advance(ulong steps)
	{
		unchecked
		{
			var currentMultiplier = Multiplier;
			var currentIncrement = _increment;

			var accumulatedMultiplier = 1UL;
			var accumulatedIncrement = 0UL;

			while (steps != 0)
			{
				if ((steps & 1UL) != 0)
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