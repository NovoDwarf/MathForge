using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.RotateMultiply;

/// <summary>
/// Mark A. Overton's RomuTrio 64-bit pseudo-random number generator with a 192-bit state.
/// </summary>
/// <remarks>
/// Based on the original implementation provided by <see href="https://romu-random.org/">Romu Random</see>.
/// The initial state is generated using <see cref="SplitMix64"/>.
/// </remarks>
/// <seealso href="https://github.com/bashtage/randomgen/tree/main/randomgen/src/romu">
/// RandomGen implementation
/// </seealso>
public sealed class RomuTrio : Random64
{
	private const ulong Multiplier = 15241094284759029579UL;

	private const int WarmupRounds = 10;
	private const int YRotation = 12;
	private const int ZRotation = 44;
	
	/// <summary>Initializes RomuTrio with a seed obtained from the system random source.</summary>
	public RomuTrio() : this(RandomSeed.Create64()) { }
	
	/// <summary>Initializes a reproducible RomuTrio stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public RomuTrio(ulong seed)
	{
		var random = new SplitMix64(seed);

		_x = random.NextUInt64();
		_y = random.NextUInt64();
		_z = random.NextUInt64();

		for (var i = 0; i < WarmupRounds; i++)
			NextUInt64();
	}
	
	/// <summary>Initializes RomuTrio from explicit generator state.</summary>
	public RomuTrio(ulong x, ulong y, ulong z)
	{
		MathGuard.ThrowIfZero(x | y | z, message: "Random state must not be all zero.");

		_x = x;
		_y = y;
		_z = z;
	}
	
	private ulong _x;
	private ulong _y;
	private ulong _z;

	/// <summary>Returns the next unsigned 64-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var x = _x;
			var y = _y;
			var z = _z;

			_x = Multiplier * z;
			_y = BitOperations.RotateLeft(y - x, YRotation);
			_z = BitOperations.RotateLeft(z - y, ZRotation);

			return x;
		}
	}
}