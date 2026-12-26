using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.RotateMultiply;

/// <summary>
/// Mark A. Overton's RomuDuo pseudo-random number generator with a 128-bit state.
/// </summary>
/// <remarks>
/// Based on the <see href="https://romu-random.org/">Romu algorithm</see>.
/// The initial state is generated using <see cref="SplitMix64"/>.
/// </remarks>
public sealed class RomuDuo : Random64
{
	private const ulong Multiplier = 15241094284759029579UL;

	private const int XRotation = 36;
	private const int YRotation = 15;
	private const int WarmupRounds = 10;

	private ulong _x;
	private ulong _y;

	/// <summary>Initializes RomuDuo with a seed obtained from the system random source.</summary>
	public RomuDuo() : this(RandomSeed.Create64()) { }

	/// <summary>Initializes a reproducible RomuDuo stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public RomuDuo(ulong seed)
	{
		var random = new SplitMix64(seed);

		_x = random.NextUInt64();
		_y = random.NextUInt64();

		for (var index = 0; index < WarmupRounds; index++)
			NextUInt64();
	}

	/// <summary>Initializes RomuDuo from explicit generator state.</summary>
	public RomuDuo(ulong x, ulong y)
	{
		MathGuard.ThrowIfZero(x | y, message: "Random state must not be all zero.");

		_x = x;
		_y = y;
	}

	/// <summary>Returns the next unsigned 64-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var x = _x;
			var y = _y;

			_x = Multiplier * y;
			_y = BitOperations.RotateLeft(y, 36) + BitOperations.RotateLeft(y, 15) - x;
		
			return x;
		}
	}
}