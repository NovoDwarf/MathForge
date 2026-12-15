using MathForge.Core;

namespace MathForge.Algorithms.Sorting;

public abstract class SortingAlgorithm<T> : MathEntity
	where T : IComparable<T>
{
	public Action<SortingStep<T>>? OnStep { get; set; }

	public abstract void Sort(T[] array);
}