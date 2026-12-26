using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Xorshift;

/// <summary>
/// Sebastiano Vigna's Xorshift1024*φ pseudo-random number generator with a 1024-bit state.
/// </summary>
/// <remarks>
/// Based on the <see href="https://prng.di.unimi.it/xorshift1024star.c"> original implementation</see>.
/// The initial state is generated using <see cref="SplitMix64"/>.
/// The generator has a period of 2^1024 - 1.
/// </remarks>
public sealed class Xorshift1024StarPhi : Random64, IJumpableRandom
{
	[InlineArray(StateSize)]
	private struct StateBuffer
	{
		private ulong _element0;
	}
	
	private const int StateSize = 16;
	private const int StateMask = StateSize - 1;

	private const ulong ScramblerMultiplier = 0x9E3779B97F4A7C13UL;

	private const int StateLeftShift = 31;
	private const int StateRightShift1 = 11;
	private const int StateRightShift2 = 30;

	private static ReadOnlySpan<ulong> JumpCoefficients =>
	[
		0x84242F96ECA9C41DUL,
		0xA3C65B8776F96855UL,
		0x5B34A39F070B5837UL,
		0x4489AFFCE4F31A1EUL,
		0x2FFEEB0A48316F40UL,
		0xDC2D9891FE68C022UL,
		0x3659132BB12FEA70UL,
		0xAAC17D8EFA43CAB8UL,
		0xC4CB815590989B13UL,
		0x5EE975283D71C93BUL,
		0x691548C86C1BD540UL,
		0x7910C41D10A1E6A5UL,
		0x0B5FC64563B3E2A8UL,
		0x047F7684E9FC949DUL,
		0xB99181F2D8F685CAUL,
		0x284600E3F30E38C3UL
	];
	
	/// <summary>Initializes Xorshift1024StarPhi with a seed obtained from the system random source.</summary>
	public Xorshift1024StarPhi() : this(RandomSeed.Create64()) { }

	/// <summary>Initializes a reproducible Xorshift1024StarPhi stream from the supplied seed.</summary>
	public Xorshift1024StarPhi(ulong seed, int position = 0)
	{
		MathGuard.ThrowIfNegative(position);
		MathGuard.ThrowIfGreaterThanOrEqual(position, StateSize);

		var random = new SplitMix64(seed);

		for (var index = 0; index < StateSize; index++)
			_state[index] = random.NextUInt64();
		
		_position = position;
	}

	/// <summary>Initializes Xorshift1024StarPhi from explicit generator state.</summary>
	public Xorshift1024StarPhi(ReadOnlySpan<ulong> state, int position = 0)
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
			var s0 = _state[_position];

			_position = (_position + 1) & StateMask;

			var s1 = _state[_position];

			s1 ^= s1 << StateLeftShift;

			_state[_position] = s1 ^ s0 ^ (s1 >> StateRightShift1) ^ (s0 >> StateRightShift2);

			return _state[_position] * ScramblerMultiplier;
		}
	}
	
	/// <summary>
	/// Advances the generator state by 2^512 steps.
	/// </summary>
	public void Jump()
		=> JumpCore(JumpCoefficients);
	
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