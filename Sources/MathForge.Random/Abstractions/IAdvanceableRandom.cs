namespace MathForge.Random.Abstractions;

/// <summary>
/// Represents a pseudo-random number generator that supports advancing its state by an arbitrary number of steps.
/// </summary>
public interface IAdvanceableRandom : IAdvanceableRandom<ulong>;

/// <summary>
/// Represents a pseudo-random number generator that supports advancing its state by an arbitrary number of steps.
/// </summary>
/// <typeparam name="TSteps">
/// The unsigned integer type used to represent the advancement distance.
/// </typeparam>
public interface IAdvanceableRandom<in TSteps> : IRandom
{
	/// <summary>
	/// Advances the generator state by the specified number of native output steps.
	/// </summary>
	/// <param name="steps">The number of steps to advance.</param>
	public void Advance(TSteps steps);
}