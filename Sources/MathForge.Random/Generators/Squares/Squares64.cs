using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Squares;

/// <summary>
/// Bernard Widynski's Squares64 counter-based pseudo-random number generator with a 64-bit key and a 64-bit counter.
/// </summary>
/// <remarks>
/// Based on the algorithm described in <see href="https://arxiv.org/abs/2004.06278">
/// Squares: A Fast Counter-Based RNG</see>.
/// Uses five rounds of middle-square transformations with Weyl sequence increments.
/// </remarks>
/// <seealso href="https://bashtage.github.io/randomgen/devel/bit_generators/squares.html"/>
public sealed class Squares64 : Random64, ICounterBasedRandom
{
	private const int Rotation = 32;
	private const int OutputShift = 32;

	private readonly ulong _key;

	/// <summary>Initializes Squares64 with a seed obtained from the system random source.</summary>
	public Squares64() : this(RandomSeed.Create64()) { }

	/// <summary>Initializes a reproducible Squares64 stream from the supplied seed.</summary>
	/// <param name="seed">Seed used to reproduce the initial state.</param>
	public Squares64(ulong seed) : this(SquaresKey.Create(seed), 0) { }

	/// <summary>Initializes Squares64 from explicit key material and the supplied stream parameters.</summary>
	/// <param name="key">Key material used to initialize the generator.</param>
	/// <param name="counter">Initial block counter.</param>
	public Squares64(ulong key, ulong counter)
	{
		SquaresKey.Validate(key);

		_key = key;
		_counter = counter;
	}
	
	/// <summary>Gets the number of native output values produced by one counter block.</summary>
	public int BlockSize => 1;

	private ulong _counter;

	/// <summary>Returns the next unsigned 64-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			var y = _counter++ * _key;
			var z = y + _key;

			var x = y;

			x = BitOperations.RotateLeft(x * x + y, Rotation);
			x = BitOperations.RotateLeft(x * x + z, Rotation);
			x = BitOperations.RotateLeft(x * x + y, Rotation);

			var result = x * x + z;

			x = BitOperations.RotateLeft(result, Rotation);

			return result ^ ((x * x + y) >> OutputShift);
		}
	}

	/// <summary>Skips the specified number of native output values without returning them.</summary>
	/// <param name="steps">Number of native outputs to skip.</param>
	public void Advance(ulong steps) 
		=> _counter = unchecked(_counter + steps);
	
	/// <summary>Advances the counter by the supplied number of output blocks.</summary>
	/// <param name="blocks">Number of complete output blocks to skip.</param>
	public void AdvanceBlocks(ulong blocks)
		=> Advance(blocks);
}