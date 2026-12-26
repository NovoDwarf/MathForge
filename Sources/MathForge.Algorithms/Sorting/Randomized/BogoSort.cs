using MathForge.Random.Abstractions;
using MathForge.Random.Sampling;

namespace MathForge.Algorithms.Sorting.Randomized;

/// <summary>Shuffles the input until it is sorted. The number of attempts is unbounded.</summary>
/// <typeparam name="T">Element type ordered by its natural comparison.</typeparam>
[UsedImplicitly]
public sealed class BogoSort<T> : SortingAlgorithm<T> where T : IComparable<T>
{
	private readonly IRandom _random;

	/// <summary>Uses the supplied random stream for the successive shuffles.</summary>
	/// <param name="random">Random stream used to permute the elements.</param>
	public BogoSort(IRandom random)
	{
		_random = random;
	}

	/// <summary>Arranges the supplied array in ascending order in place.</summary>
	/// <param name="array">Array modified by the algorithm.</param>
	public override void Sort(T[] array)
	{
		while (!IsSorted(array))
		{
			FisherYatesShuffle.Shuffle(array, _random);

			OnStep?.Invoke(new SortingStep<T>
			{
				Array = (T[])array.Clone(),
				Left = 0,
				Right = array.Length - 1
			});
		}
	}

	private static bool IsSorted(T[] array)
	{
		for (var i = 1; i < array.Length; i++)
		{
			if (array[i - 1].CompareTo(array[i]) > 0)
				return false;
		}

		return true;
	}
}