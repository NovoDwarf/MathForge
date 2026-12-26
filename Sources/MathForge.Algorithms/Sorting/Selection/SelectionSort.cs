namespace MathForge.Algorithms.Sorting.Selection;

/// <summary>Selects the smallest remaining element for each position in turn.</summary>
/// <typeparam name="T">Element type ordered by its natural comparison.</typeparam>
[UsedImplicitly]
public sealed class SelectionSort<T> : SortingAlgorithm<T> where T : IComparable<T>
{
	/// <summary>Arranges the supplied array in ascending order in place.</summary>
	/// <param name="array">Array modified by the algorithm.</param>
	public override void Sort(T[] array)
	{
		for (var i = 0; i < array.Length - 1; i++)
		{
			var minIndex = i;

			for (var j = i + 1; j < array.Length; j++)
			{
				if (array[j].CompareTo(array[minIndex]) < 0)
					minIndex = j;
			}

			if (minIndex == i)
				continue;

			(array[i], array[minIndex]) = (array[minIndex], array[i]);

			OnStep?.Invoke(new SortingStep<T>
			{
				Array = (T[])array.Clone(),
				Left = i,
				Right = minIndex
			});
		}
	}
}