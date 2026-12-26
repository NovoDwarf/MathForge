using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Sfc;

/// <summary>
/// Chris Doty-Humphrey's 64-bit Small Fast Chaotic (SFC) pseudo-random number generator.
/// </summary>
/// <remarks>
/// Based on the implementation provided by <see href="https://github.com/bashtage/randomgen/tree/main/randomgen/src/sfc">RandomGen</see>.
/// The initial state is generated using <see cref="SplitMix64"/>.
/// </remarks>
/// <seealso href="https://pracrand.sourceforge.net/">
/// PractRand
/// </seealso>
public sealed class Sfc64 : Random64
{
	private const int WarmupRounds = 12;
	
	private const int Rotation = 24;
	private const int RightShift = 11;
	private const int LeftShift = 3;
	
	/// <summary>Initializes Sfc64 with a seed obtained from the system random source.</summary>
	public Sfc64() : this(RandomSeed.Create64()) { }
	
	/// <summary>Initializes a reproducible Sfc64 stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public Sfc64(ulong seed)
	{
		var random = new SplitMix64(seed);

		_a = random.NextUInt64();
		_b = random.NextUInt64();
		_c = random.NextUInt64();

		_counter = 1;

		for (var i = 0; i < WarmupRounds; i++)
			NextUInt64();
	}
	
	private ulong _a;
	private ulong _b;
	private ulong _c;
	private ulong _counter;

	/// <summary>Returns the next unsigned 64-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var result = _a + _b + _counter++;

			_a = _b ^ (_b >> RightShift);
			_b = _c + (_c << LeftShift);
			_c = BitOperations.RotateLeft(_c, Rotation) + result;

			return result;
		}
	}
}