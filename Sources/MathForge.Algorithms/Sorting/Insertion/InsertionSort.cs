namespace MathForge.Algorithms.Sorting.Insertion;

/// <summary>Extends a sorted prefix by shifting larger elements to the right.</summary>
/// <typeparam name="T">Element type ordered by its natural comparison.</typeparam>
[UsedImplicitly]
public sealed class InsertionSort<T> : SortingAlgorithm<T> where T : IComparable<T>
{
	/// <summary>Arranges the supplied array in ascending order in place.</summary>
	/// <param name="array">Array modified by the algorithm.</param>
	public override void Sort(T[] array)
	{
		for (var i = 1; i < array.Length; i++)
		{
			var j = i;

			while (j > 0 && array[j - 1].CompareTo(array[j]) > 0)
			{
				(array[j - 1], array[j]) = (array[j], array[j - 1]);

				OnStep?.Invoke(new SortingStep<T>
				{
					Array = (T[])array.Clone(),
					Left = j - 1,
					Right = j
				});

				j--;
			}
		}
	}
}