using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.RotateMultiply;

/// <summary>
/// Mark A. Overton's RomuQuad pseudo-random number generator with a 128-bit state and 64-bit output.
/// </summary>
/// <remarks>
/// Based on the <see href="https://romu-random.org/">Romu algorithm</see>.
/// The initial state is generated using <see cref="SplitMix32"/>.
/// </remarks>
public sealed class RomuQuad64 : Random64
{
	private const ulong Multiplier = 15241094284759029579UL;

	private const int WRotation = 52;
	private const int ZRotation = 19;

	private const int WarmupRounds = 10;

	private ulong _w;
	private ulong _x;
	private ulong _y;
	private ulong _z;

	/// <summary>Initializes RomuQuad64 with a seed obtained from the system random source.</summary>
	public RomuQuad64() : this(RandomSeed.Create32()) { }

	/// <summary>Initializes a reproducible RomuQuad64 stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public RomuQuad64(uint seed)
	{
		var random = new SplitMix32(seed);

		_w = random.NextUInt64();
		_x = random.NextUInt64();
		_y = random.NextUInt64();
		_z = random.NextUInt64();

		for (var index = 0; index < WarmupRounds; index++)
			NextUInt64();
	}

	/// <summary>Initializes RomuQuad64 from explicit generator state.</summary>
	public RomuQuad64(ulong w, ulong x, ulong y, ulong z)
	{
		MathGuard.ThrowIfZero(w | x | y | z, message: "Random state must not be all zero.");

		_w = w;
		_x = x;
		_y = y;
		_z = z;
	}

	/// <summary>Returns the next unsigned 64-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var w = _w;
			var x = _x;
			var y = _y;
			var z = _z;

			_w = Multiplier * z;
			_x = z + BitOperations.RotateLeft(w, WRotation);
			_y = y - x;
			_z = BitOperations.RotateLeft(y + w, ZRotation);

			return x;
		}
	}
}