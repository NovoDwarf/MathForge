using MathForge.Core;

namespace MathForge.Algorithms.Sorting;

/// <summary>Base class for array sorting algorithms with an optional progress callback.</summary>
/// <typeparam name="T">Element type ordered by its natural comparison.</typeparam>
public abstract class SortingAlgorithm<T> : MathEntity where T : IComparable<T>
{
	/// <summary>Gets or sets the callback invoked when the algorithm reports a step.</summary>
	public Action<SortingStep<T>>? OnStep { get; set; }

	/// <summary>Arranges the supplied array in ascending order in place.</summary>
	/// <param name="array">Array modified by the algorithm.</param>
	public abstract void Sort(T[] array);
}