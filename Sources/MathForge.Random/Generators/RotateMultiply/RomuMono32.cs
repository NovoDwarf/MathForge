using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.RotateMultiply;

/// <summary>
/// Mark A. Overton's RomuMono32 pseudo-random number generator with a 32-bit state and 16-bit output.
/// </summary>
/// <remarks>
/// Based on the <see href="https://romu-random.org/">Romu algorithm</see>.
/// Returns the upper 16 bits of the state before each transition.
/// The initial state is restricted to the range [2^29, 2^30).
/// </remarks>
public sealed class RomuMono32 : Random16
{
	private const uint Multiplier = 3611795771U;

	private const int StateRotation = 12;
	private const int OutputShift = 16;

	private const uint SeedMask = 0x1FFFFFFFU;
	private const uint SeedOffset = 0x20000000U;

	private uint _state;

	/// <summary>Initializes RomuMono32 with a seed obtained from the system random source.</summary>
	public RomuMono32() : this(RandomSeed.Create32()) { }

	/// <summary>Initializes a reproducible RomuMono32 stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public RomuMono32(uint seed)
	{
		_state = (seed & SeedMask) + SeedOffset;
	}

	/// <summary>Returns the next unsigned 16-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ushort NextUInt16()
	{
		unchecked
		{
			var result = (ushort)(_state >> OutputShift);

			_state = BitOperations.RotateLeft(_state * Multiplier, StateRotation);

			return result;
		}
	}
}