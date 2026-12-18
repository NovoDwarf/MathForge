using MathForge.Random.Abstractions;
using MathForge.Random.Sampling;

namespace MathForge.Algorithms.Sorting.Randomized;

[UsedImplicitly]
public sealed class BogoSort<T> : SortingAlgorithm<T> where T : IComparable<T>
{
	private readonly IRandom _random;

	public BogoSort(IRandom random)
	{
		_random = random;
	}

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