using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Xoshiro;

/// <summary>
/// David Blackman and Sebastiano Vigna's Xoshiro256** pseudo-random number generator with a 256-bit state.
/// </summary>
/// <remarks>
/// Based on the <see href="https://prng.di.unimi.it/xoshiro256starstar.c"> original implementation</see>.
/// The initial state is generated using <see cref="SplitMix64"/>.
/// </remarks>
/// <seealso href="https://prng.di.unimi.it/"/>
public sealed class Xoshiro256StarStar : Random64, ILongJumpableRandom
{
	private const ulong ScramblerMultiplier1 = 5;
	private const ulong ScramblerMultiplier2 = 9;
	private const int ScramblerRotation = 7;

	private const int StateShift = 17;
	private const int StateRotation = 45;

	private static ReadOnlySpan<ulong> JumpCoefficients =>
	[
		0x180EC6D33CFD0ABAUL,
		0xD5A61266F0C9392CUL,
		0xA9582618E03FC9AAUL,
		0x39ABDC4529B1661CUL
	];

	private static ReadOnlySpan<ulong> LongJumpCoefficients =>
	[
		0x76E15D3EFEFDCBBFUL,
		0xC5004E441C522FB3UL,
		0x77710069854EE241UL,
		0x39109BB02ACBE635UL
	];
	
	/// <summary>Initializes Xoshiro256StarStar with a seed obtained from the system random source.</summary>
	public Xoshiro256StarStar() : this(RandomSeed.Create64()) { }
	
	/// <summary>Initializes a reproducible Xoshiro256StarStar stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public Xoshiro256StarStar(ulong seed)
	{
		var random = new SplitMix64(seed);

		_s0 = random.NextUInt64();
		_s1 = random.NextUInt64();
		_s2 = random.NextUInt64();
		_s3 = random.NextUInt64();
	}

	/// <summary>Initializes Xoshiro256StarStar from explicit generator state.</summary>
	public Xoshiro256StarStar(ulong s0, ulong s1, ulong s2, ulong s3)
	{
		MathGuard.ThrowIfZero(s0 | s1 | s2 | s3, message: "Random state must not be all zero.");

		_s0 = s0;
		_s1 = s1;
		_s2 = s2;
		_s3 = s3;
	}
	
	private ulong _s0;
	private ulong _s1;
	private ulong _s2;
	private ulong _s3;

	/// <summary>Returns the next unsigned 64-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var result = BitOperations.RotateLeft(_s1 * ScramblerMultiplier1, ScramblerRotation) * ScramblerMultiplier2;
			var shifted = _s1 << StateShift;

			_s2 ^= _s0;
			_s3 ^= _s1;
			_s1 ^= _s2;
			_s0 ^= _s3;

			_s2 ^= shifted;
			_s3 = BitOperations.RotateLeft(_s3, StateRotation);

			return result;
		}
	}

	/// <summary>
	/// Advances the generator state by 2^128 steps.
	/// </summary>
	public void Jump()
		=> JumpCore(JumpCoefficients);

	/// <summary>
	/// Advances the generator state by 2^192 steps.
	/// </summary>
	public void LongJump()
		=> JumpCore(LongJumpCoefficients);

	private void JumpCore(ReadOnlySpan<ulong> coefficients)
	{
		ulong s0 = 0;
		ulong s1 = 0;
		ulong s2 = 0;
		ulong s3 = 0;

		foreach (var coefficient in coefficients)
		{
			for (var bit = 0; bit < Bits.Bits64; bit++)
			{
				if ((coefficient & (1UL << bit)) != 0)
				{
					s0 ^= _s0;
					s1 ^= _s1;
					s2 ^= _s2;
					s3 ^= _s3;
				}

				NextUInt64();
			}
		}

		_s0 = s0;
		_s1 = s1;
		_s2 = s2;
		_s3 = s3;
	}
}