using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.RotateMultiply;

/// <summary>
/// Mark A. Overton's RomuTrio32 pseudo-random number generator with a 96-bit state.
/// </summary>
/// <remarks>
/// Based on the <see href="https://romu-random.org/">Romu algorithm</see>.
/// The initial state is generated using <see cref="SplitMix32"/>.
/// </remarks>
public sealed class RomuTrio32 : Random32
{
	private const uint Multiplier = 3323815723U;

	private const int YRotation = 6;
	private const int ZRotation = 22;
	private const int WarmupRounds = 10;

	private uint _x;
	private uint _y;
	private uint _z;

	/// <summary>Initializes RomuTrio32 with a seed obtained from the system random source.</summary>
	public RomuTrio32() : this(RandomSeed.Create32()) { }

	/// <summary>Initializes a reproducible RomuTrio32 stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public RomuTrio32(uint seed)
	{
		var random = new SplitMix32(seed);

		_x = random.NextUInt32();
		_y = random.NextUInt32();
		_z = random.NextUInt32();

		for (var index = 0; index < WarmupRounds; index++)
			NextUInt32();
	}

	/// <summary>Initializes RomuTrio32 from explicit generator state.</summary>
	public RomuTrio32(uint x, uint y, uint z)
	{
		MathGuard.ThrowIfZero(x | y | z, message: "Random state must not be all zero.");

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