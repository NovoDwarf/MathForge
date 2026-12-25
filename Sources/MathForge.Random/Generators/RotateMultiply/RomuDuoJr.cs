using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.RotateMultiply;

/// <summary>
/// Mark A. Overton's RomuDuoJr pseudo-random number generator with a 128-bit state.
/// </summary>
/// <remarks>
/// Based on the <see href="https://romu-random.org/">Romu algorithm</see>.
/// A simplified variant of <see cref="RomuDuo"/>.
/// The initial state is generated using <see cref="SplitMix64"/>.
/// </remarks>
public sealed class RomuDuoJr : Random64
{
	private const ulong Multiplier = 15241094284759029579UL;

	private const int YRotation = 27;
	private const int WarmupRounds = 10;

	private ulong _x;
	private ulong _y;

	public RomuDuoJr() : this(RandomSeed.Create64()) { }

	public RomuDuoJr(ulong seed)
	{
		var random = new SplitMix64(seed);

		_x = random.NextUInt64();
		_y = random.NextUInt64();

		for (var index = 0; index < WarmupRounds; index++)
			NextUInt64();
	}

	public RomuDuoJr(ulong x, ulong y)
	{
		MathGuard.ThrowIfZero(x | y,
			message: "Random state must not be all zero.");

		_x = x;
		_y = y;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var x = _x;
			var y = _y;

			_x = Multiplier * y;
			_y = BitOperations.RotateLeft(y - x, YRotation);

			return x;
		}
	}
}