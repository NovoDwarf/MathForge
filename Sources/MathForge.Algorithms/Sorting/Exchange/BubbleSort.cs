using MathForge.Core.Attributes;

namespace MathForge.Algorithms.Sorting.Exchange;

/// <summary>Orders elements by repeatedly exchanging adjacent inversions.</summary>
/// <typeparam name="T">Element type ordered by its natural comparison.</typeparam>
[UsedImplicitly]
[Categories("Sort", "Exchange")]
public sealed class BubbleSort<T> : SortingAlgorithm<T> where T : IComparable<T>
{
	/// <summary>Arranges the supplied array in ascending order in place.</summary>
	/// <param name="array">Array modified by the algorithm.</param>
	public override void Sort(T[] array)
	{
		for (var i = array.Length - 1; i > 0; i--)
		{
			var swapped = false;

			for (var j = 0; j < i; j++)
			{
				if (array[j].CompareTo(array[j + 1]) <= 0)
					continue;

				(array[j], array[j + 1]) = (array[j + 1], array[j]);

				swapped = true;

				OnStep?.Invoke(new SortingStep<T> { Array = (T[])array.Clone(), Left = j, Right = j + 1 });
			}

			if (!swapped)
				break;
		}
	}
}