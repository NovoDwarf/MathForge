using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Sfc;

/// <summary>
/// Chris Doty-Humphrey’s Small Fast Chaotic pseudo random number generator
/// </summary>
public sealed class Sfc64 : Random64
{
	private ulong _a;
	private ulong _b;
	private ulong _c;
	private ulong _counter;

	public Sfc64() : this(RandomSeed.Create64()) { }
	
	public Sfc64(ulong seed)
	{
		var random = new SplitMix64(seed);

		_a = random.NextUInt64();
		_b = random.NextUInt64();
		_c = random.NextUInt64();

		_counter = 1;

		for (var i = 0; i < 12; i++)
			NextUInt64();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var result = _a + _b + _counter++;

			_a = _b ^ (_b >> 11);
			_b = _c + (_c << 3);
			_c = BitOperations.RotateLeft(_c, 24) + result;

			return result;
		}
	}
}