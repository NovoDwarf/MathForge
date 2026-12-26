namespace MathForge.Algorithms.Sorting;

/// <summary>Captures the array and indices involved in one sorting operation.</summary>
/// <typeparam name="T">Element type ordered by its natural comparison.</typeparam>
public sealed class SortingStep<T>
{
	/// <summary>Gets the array shown at this step.</summary>
	public required T[] Array { get; init; }

	/// <summary>Gets the left index for the current operation.</summary>
	public int Left { get; init; }
	
	/// <summary>Gets the right index for the current operation.</summary>
	public int Right { get; init; }
	
	/// <summary>Gets the midpoint or pivot index when the operation has one.</summary>
	public int? Middle { get; init; }
}