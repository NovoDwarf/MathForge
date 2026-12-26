using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Xoroshiro;

/// <summary>
/// David Blackman and Sebastiano Vigna's Xoroshiro128++ pseudo-random number generator with a 128-bit state.
/// </summary>
/// <remarks>
/// Based on the <see href="https://prng.di.unimi.it/xoroshiro128plusplus.c"> original implementation</see>.
/// The initial state is generated using <see cref="SplitMix64"/>.
/// </remarks>
/// <seealso href="https://prng.di.unimi.it/"/>
public sealed class Xoroshiro128PlusPlus : Random64, ILongJumpableRandom
{
	private const int ScramblerRotation = 17;

	private const int StateRotation1 = 49;
	private const int StateRotation2 = 28;
	private const int StateShift = 21;

	private static ReadOnlySpan<ulong> JumpCoefficients =>
	[
		0x2BD7A6A6E99C2DDCUL,
		0x0992CCAF6A6FCA05UL
	];

	private static ReadOnlySpan<ulong> LongJumpCoefficients =>
	[
		0x360FD5F2CF8D5D99UL,
		0x9C6E6877736C46E3UL
	];

	/// <summary>Initializes Xoroshiro128PlusPlus with a seed obtained from the system random source.</summary>
	public Xoroshiro128PlusPlus() : this(RandomSeed.Create64()) { }
	
	/// <summary>Initializes a reproducible Xoroshiro128PlusPlus stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public Xoroshiro128PlusPlus(ulong seed)
	{
		var random = new SplitMix64(seed);

		_s0 = random.NextUInt64();
		_s1 = random.NextUInt64();
	}

	/// <summary>Initializes Xoroshiro128PlusPlus from explicit generator state.</summary>
	public Xoroshiro128PlusPlus(ulong s0, ulong s1)
	{
		MathGuard.ThrowIfZero(s0 | s1, message: "Random state must not be all zero.");
		
		_s0 = s0;
		_s1 = s1;
	}

	private ulong _s0;
	private ulong _s1;
	
	/// <summary>Returns the next unsigned 64-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var s0 = _s0;
			var s1 = _s1;

			var result = BitOperations.RotateLeft(s0 + s1, ScramblerRotation) + s0;

			s1 ^= s0;

			_s0 = BitOperations.RotateLeft(s0, StateRotation1) ^ s1 ^ (s1 << StateShift);
			_s1 = BitOperations.RotateLeft(s1, StateRotation2);

			return result;
		}
	}

	/// <summary>
	/// Advances the generator state by 2^64 steps.
	/// </summary>
	public void Jump() 
		=> JumpCore(JumpCoefficients);

	/// <summary>
	/// Advances the generator state by 2^96 steps.
	/// </summary>
	public void LongJump() 
		=> JumpCore(LongJumpCoefficients);

	private void JumpCore(ReadOnlySpan<ulong> coefficients)
	{
		ulong s0 = 0;
		ulong s1 = 0;

		foreach (var coefficient in coefficients)
		{
			for (var bit = 0; bit < Bits.Bits64; bit++)
			{
				if ((coefficient & (1UL << bit)) != 0)
				{
					s0 ^= _s0;
					s1 ^= _s1;
				}

				NextUInt64();
			}
		}

		_s0 = s0;
		_s1 = s1;
	}
}