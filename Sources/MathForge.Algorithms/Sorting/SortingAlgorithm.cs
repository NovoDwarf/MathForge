using MathForge.Core;
using MathForge.Processing.Entities;

namespace MathForge.Processing;

public abstract class SortingAlgorithm<T> : MathEntity
	where T : IComparable<T>
{
	public Action<SortingStep<T>>? OnStep { get; set; }

	public abstract void Sort(T[] array);
}