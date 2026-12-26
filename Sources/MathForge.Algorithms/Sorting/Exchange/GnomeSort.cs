using MathForge.Core.Attributes;

namespace MathForge.Algorithms.Sorting.Exchange;

/// <summary>Moves backward after each adjacent swap until the sorted prefix is restored.</summary>
/// <typeparam name="T">Element type ordered by its natural comparison.</typeparam>
[UsedImplicitly]
[Categories("Sort", "Exchange")]
public sealed class GnomeSort<T> : SortingAlgorithm<T> where T : IComparable<T>
{
	/// <summary>Arranges the supplied array in ascending order in place.</summary>
	/// <param name="array">Array modified by the algorithm.</param>
	public override void Sort(T[] array)
	{
		var i = 1;

		while (i < array.Length)
		{
			if (i == 0 || array[i - 1].CompareTo(array[i]) <= 0)
			{
				i++;
				continue;
			}

			(array[i - 1], array[i]) = (array[i], array[i - 1]);

			OnStep?.Invoke(new SortingStep<T>
			{
				Array = (T[])array.Clone(),
				Left = i - 1,
				Right = i
			});

			i--;
		}
	}
}