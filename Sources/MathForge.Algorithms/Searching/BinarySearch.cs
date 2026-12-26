namespace MathForge.Algorithms.Searching;

/// <summary>Searches an ascending sequence by halving the candidate range after each comparison.</summary>
/// <typeparam name="T">Element type ordered by its natural comparison.</typeparam>
[UsedImplicitly]
public sealed class BinarySearch<T> where T : IComparable<T>
{
	/// <summary>Gets or sets the callback invoked when the algorithm reports a step.</summary>
	public Action<SearchStep<T>>? OnStep { get; set; }

	/// <summary>Returns the zero-based index of a matching value in ascending input, or -1 if no match exists.</summary>
	/// <param name="array">Ascending sequence to search.</param>
	/// <param name="value">Value to locate.</param>
	/// <returns>A matching index, or -1 when the value is absent. Duplicate values need not resolve to the first match.</returns>
	public int Search(ReadOnlySpan<T> array, T value)
	{
		var left = 0;
		var right = array.Length - 1;

		while (left <= right)
		{
			var middle = left + (right - left) / 2;

			OnStep?.Invoke(new SearchStep<T>
			{
				Left = left,
				Middle = middle,
				Right = right,
				Value = value,
				Current = array[middle]
			});

			var comparison = array[middle].CompareTo(value);

			switch (comparison)
			{
				case 0: return middle;
				case < 0: left = middle + 1; break;
				default: right = middle - 1; break;
			}
		}

		return -1;
	}
}