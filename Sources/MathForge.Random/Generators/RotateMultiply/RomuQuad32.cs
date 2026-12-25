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

	public RomuQuad32() : this(RandomSeed.Create32()) { }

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

	public RomuQuad32(uint w, uint x, uint y, uint z)
	{
		MathGuard.ThrowIfZero(w | x | y | z, message: "Random state must not be all zero.");

		_w = w;
		_x = x;
		_y = y;
		_z = z;
	}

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