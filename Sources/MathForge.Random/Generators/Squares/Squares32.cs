using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Squares;

/// <summary>
/// Bernard Widynski's Squares32 counter-based pseudo-random number generator with a 64-bit key and 32-bit output.
/// </summary>
/// <remarks>
/// Based on the algorithm described in <see href="https://arxiv.org/abs/2004.06278">Squares: A Fast Counter-Based RNG</see>.
/// Uses four rounds of middle-square transformations with Weyl sequence increments.
/// </remarks>
/// <seealso cref="Squares64"/>
public sealed class Squares32 : Random32, ICounterBasedRandom
{
	private const int Rotation = 32;
	private const int OutputShift = 32;

	private readonly ulong _key;
	private ulong _counter;

	public Squares32() : this(RandomSeed.Create64()) { }

	public Squares32(ulong seed) : this(SquaresKey.Create(seed), 0) { }

	public Squares32(ulong key, ulong counter)
	{
		SquaresKey.Validate(key);

		_key = key;
		_counter = counter;
	}
	
	public int BlockSize => 1;
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override uint NextUInt32()
	{
		unchecked
		{
			var y = _counter++ * _key;
			var z = y + _key;

			var x = y;

			x = BitOperations.RotateLeft(x * x + y, Rotation);
			x = BitOperations.RotateLeft(x * x + z, Rotation);
			x = BitOperations.RotateLeft(x * x + y, Rotation);

			return (uint)((x * x + z) >> OutputShift);
		}
	}
	
	public void Advance(ulong steps) 
		=> _counter = unchecked(_counter + steps);
	
	public void AdvanceBlocks(ulong blocks)
		=> Advance(blocks);
}