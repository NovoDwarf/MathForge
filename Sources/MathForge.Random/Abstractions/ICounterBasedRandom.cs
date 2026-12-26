namespace MathForge.Random.Abstractions;

/// <summary>
/// Represents a counter-based pseudo-random number generator.
/// </summary>
public interface ICounterBasedRandom : ICounterBasedRandom<ulong>, IAdvanceableRandom;

/// <summary>
/// Represents a counter-based pseudo-random number generator.
/// </summary>
/// <typeparam name="TCounter">
/// The unsigned integer type used to represent the counter.
/// </typeparam>
public interface ICounterBasedRandom<TCounter> : IAdvanceableRandom<TCounter> where TCounter : struct
{
	/// <summary>
	/// Gets the number of native output values generated per block.
	/// </summary>
	public int BlockSize { get; }

	/// <summary>
	/// Advances the generator by the specified number of blocks
	/// while preserving the current position within a block.
	/// </summary>
	/// <param name="blocks">The number of blocks to advance.</param>
	public void AdvanceBlocks(TCounter blocks);
}