using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Xoroshiro;

/// <summary>
/// David Blackman and Sebastiano Vigna's Xoroshiro1024** pseudo-random number generator with a 1024-bit state.
/// </summary>
/// <remarks>
/// Based on the <see href="https://prng.di.unimi.it/xoroshiro1024starstar.c"> original implementation</see>.
/// The initial state is generated using <see cref="SplitMix64"/>.
/// The generator has a period of 2^1024 - 1.
/// </remarks>
/// <seealso href="https://prng.di.unimi.it/"/>
public sealed class Xoroshiro1024StarStar : Random64, ILongJumpableRandom
{
	[InlineArray(StateSize)]
	private struct StateBuffer
	{
		private ulong _element0;
	}
	
	private const int StateSize = 16;
	private const int StateMask = StateSize - 1;

	private const ulong ScramblerMultiplier1 = 5;
	private const ulong ScramblerMultiplier2 = 9;
	private const int ScramblerRotation = 7;

	private const int StateRotation1 = 25;
	private const int StateRotation2 = 36;
	private const int StateShift = 27;
	
	private static ReadOnlySpan<ulong> JumpCoefficients =>
	[
		0x931197D8E3177F17UL, 
		0xB59422E0B9138C5FUL, 
		0xF06A6AFB49D668BBUL, 
		0xACB8A6412C8A1401UL,
		0x12304EC85F0B3468UL, 
		0xB7DFE7079209891EUL, 
		0x405B7EEC77D9EB14UL,
		0x34EAD68280C44E4AUL, 
		0xE0E4BA3E0AC9E366UL, 
		0x8F46EDA8348905B7UL,
		0x328BF4DBAD90D6FFUL, 
		0xC8FD6FB31C9EFFC3UL, 
		0xE899D452D4B67652UL,
		0x45F387286ADE3205UL, 
		0x3864F454A8920BDUL, 
		0xA68FA28725B1B384UL
	];

	private static ReadOnlySpan<ulong> LongJumpCoefficients =>
	[
		0x7374156360BBF00FUL, 
		0x4630C2EFA3B3C1F6UL, 
		0x6654183A892786B1UL, 
		0x94F7BFCBFB0F1661UL,
		0x27D8243D3D13EB2DUL,
		0x9701730F3DFB300FUL, 
		0x2F293BAAE6F604ADUL,
		0xA661831CB60CD8B6UL, 
		0x68280C77D9FE008CUL, 
		0x50554160F5BA9459UL,
		0x2FC20B17EC7B2A9AUL, 
		0x49189BBDC8EC9F8FUL, 
		0x92A65BCA41852CC1UL,
		0xF46820DD0509C12AUL, 
		0x52B00C35FBF92185UL, 
		0x1E5B3B7F589E03C1UL
	];
	
	/// <summary>Initializes Xoroshiro1024StarStar with a seed obtained from the system random source.</summary>
	public Xoroshiro1024StarStar() : this(RandomSeed.Create64()) { }

	/// <summary>Initializes a reproducible Xoroshiro1024StarStar stream from the supplied seed.</summary>
	public Xoroshiro1024StarStar(ulong seed, int position = 0)
	{
		MathGuard.ThrowIfNegative(position);
		MathGuard.ThrowIfGreaterThanOrEqual(position, StateSize);

		RandomSeed.Expand64(seed, _state);

		_position = position;
	}

	/// <summary>Initializes Xoroshiro1024StarStar from explicit generator state.</summary>
	public Xoroshiro1024StarStar(ReadOnlySpan<ulong> state, int position = 0)
	{
		MathGuard.ThrowIfNotEquals(state.Length, StateSize, nameof(state));
		MathGuard.ThrowIfNegative(position);
		MathGuard.ThrowIfGreaterThanOrEqual(position, StateSize);
		
		ulong combined = 0;

		foreach (var value in state)
			combined |= value;

		MathGuard.ThrowIfZero(combined, message: "Random state must not be all zero.");

		_position = position;
		state.CopyTo(_state);
	}
	
	private StateBuffer _state;
	private int _position;
	
	/// <summary>Returns the next unsigned 64-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var previousPosition = _position;

			_position = (_position + 1) & StateMask;

			var s0 = _state[_position];
			var s15 = _state[previousPosition];

			var result = BitOperations.RotateLeft(s0 * ScramblerMultiplier1, ScramblerRotation) * ScramblerMultiplier2;

			s15 ^= s0;

			_state[previousPosition] = BitOperations.RotateLeft(s0, StateRotation1) ^ s15 ^ (s15 << StateShift);
			_state[_position] = BitOperations.RotateLeft(s15, StateRotation2);

			return result;
		}
	}
	
	/// <summary>
	/// Advances the generator state by 2^512 steps.
	/// </summary>
	public void Jump()
		=> JumpCore(JumpCoefficients);

	/// <summary>
	/// Advances the generator state by 2^768 steps.
	/// </summary>
	public void LongJump()
		=> JumpCore(LongJumpCoefficients);

	private void JumpCore(ReadOnlySpan<ulong> coefficients)
	{
		Span<ulong> accumulator = stackalloc ulong[StateSize];
		accumulator.Clear();

		foreach (var coefficient in coefficients)
		{
			for (var bit = 0; bit < Bits.Bits64; bit++)
			{
				if ((coefficient & (1UL << bit)) != 0)
				{
					for (var index = 0; index < StateSize; index++)
					{
						var stateIndex = (index + _position) & StateMask;

						accumulator[index] ^= _state[stateIndex];
					}
				}

				NextUInt64();
			}
		}

		for (var index = 0; index < StateSize; index++)
		{
			var stateIndex = (index + _position) & StateMask;

			_state[stateIndex] = accumulator[index];
		}
	}
}