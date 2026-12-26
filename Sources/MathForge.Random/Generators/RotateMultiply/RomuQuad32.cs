using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.RotateMultiply;

/// <summary>
/// Mark A. Overton's RomuQuad32 pseudo-random number generator with a 128-bit state and 32-bit output.
/// </summary>
/// <remarks>
/// Based on the <see href="https://romu-random.org/">Romu algorithm</see>.
/// The initial state is generated using <see cref="SplitMix32"/>.
/// </remarks>
public sealed class RomuQuad32 : Random32
{
	private const uint Multiplier = 3323815723U;

	private const int WRotation = 26;
	private const int YRotation = 9;
	private const int WarmupRounds = 10;

	private uint _w;
	private uint _x;
	private uint _y;
	private uint _z;

	/// <summary>Initializes RomuQuad32 with a seed obtained from the system random source.</summary>
	public RomuQuad32() : this(RandomSeed.Create32()) { }

	/// <summary>Initializes a reproducible RomuQuad32 stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public RomuQuad32(uint seed)
	{
		var random = new SplitMix32(seed);

		_w = random.NextUInt32();
		_x = random.NextUInt32();
		_y = random.NextUInt32();
		_z = random.NextUInt32();

		for (var index = 0; index < WarmupRounds; index++)
			NextUInt32();
	}

	/// <summary>Initializes RomuQuad32 from explicit generator state.</summary>
	public RomuQuad32(uint w, uint x, uint y, uint z)
	{
		MathGuard.ThrowIfZero(w | x | y | z, message: "Random state must not be all zero.");

		_w = w;
		_x = x;
		_y = y;
		_z = z;
	}

	/// <summary>Returns the next unsigned 32-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override uint NextUInt32()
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
			_z = BitOperations.RotateLeft(y + w, YRotation);

			return x;
		}
	}
}