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

	public Squares64() : this(RandomSeed.Create64()) { }

	public Squares64(ulong seed) : this(SquaresKey.Create(seed), 0) { }

	public Squares64(ulong key, ulong counter)
	{
		SquaresKey.Validate(key);

		_key = key;
		_counter = counter;
	}
	
	public int BlockSize => 1;

	private ulong _counter;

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

	public void Advance(ulong steps) 
		=> _counter = unchecked(_counter + steps);
	
	public void AdvanceBlocks(ulong blocks)
		=> Advance(blocks);
}