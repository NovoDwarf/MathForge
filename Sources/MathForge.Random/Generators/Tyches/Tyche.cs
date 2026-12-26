using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Tyches;

/// <summary>
/// Samuel Neves and Filipe Araujo's Tyche pseudo-random number generator with a 128-bit state and 32-bit output.
/// </summary>
/// <remarks>
/// Uses an addition-rotation-XOR (ARX) construction derived from the ChaCha quarter-round function.
/// This generator is not intended for cryptographic applications.
/// </remarks>
/// <seealso href="https://bashtage.github.io/randomgen/bit_generators/tyche.html"/>
public sealed class Tyche : Random32
{
	private const int Rotation1 = 16;
	private const int Rotation2 = 12;
	private const int Rotation3 = 8;
	private const int Rotation4 = 7;

	private const int WarmupRounds = 20;

	private const uint InitialStateC = 0x9E3779B9U;
	private const uint InitialStateD = 0x518DC14FU;

	private uint _a;
	private uint _b;
	private uint _c;
	private uint _d;

	/// <summary>Initializes Tyche with a seed obtained from the system random source.</summary>
	public Tyche() : this(RandomSeed.Create64()) { }

	/// <summary>Initializes a reproducible Tyche stream from the supplied seed and stream selector.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	/// <param name="stream">Sequence selector for independent generator state.</param>
	public Tyche(ulong seed, uint stream = 0)
	{
		_a = (uint)(seed >> 32);
		_b = unchecked((uint)seed);
		_c = InitialStateC;
		_d = InitialStateD ^ stream;

		for (var index = 0; index < WarmupRounds; index++)
			NextUInt32();
	}

	/// <summary>Returns the next unsigned 32-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override uint NextUInt32()
	{
		unchecked
		{
			_a += _b;
			_d = BitOperations.RotateLeft(_d ^ _a, Rotation1);

			_c += _d;
			_b = BitOperations.RotateLeft(_b ^ _c, Rotation2);

			_a += _b;
			_d = BitOperations.RotateLeft(_d ^ _a, Rotation3);

			_c += _d;
			_b = BitOperations.RotateLeft(_b ^ _c, Rotation4);

			return _a;
		}
	}
}