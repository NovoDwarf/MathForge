using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.RotateMultiply;

/// <summary>
/// Mark A. Overton’s quad and trio rotate-multiply-based generators
/// </summary>
public sealed class Romu : Random64
{
	private const ulong Multiplier = 15241094284759029579UL;

	private ulong _x;
	private ulong _y;
	private ulong _z;

	public Romu() : this(RandomSeed.Create64()) { }
	
	public Romu(ulong seed)
	{
		var random = new SplitMix64(seed);

		_x = random.NextUInt64();
		_y = random.NextUInt64();
		_z = random.NextUInt64();

		for (var i = 0; i < 10; i++)
			NextUInt64();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var x = _x;
			var y = _y;
			var z = _z;

			_x = Multiplier * z;
			_y = BitOperations.RotateLeft(y - x, 12);
			_z = BitOperations.RotateLeft(z - y, 44);

			return x;
		}
	}
}