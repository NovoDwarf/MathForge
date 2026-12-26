namespace MathForge.Graphs.Results;

/// <summary>Reports whether a path exists and, if so, its cost and vertices.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
/// <typeparam name="TDistance">Numeric type representing the path cost.</typeparam>
public sealed class ShortestPathResult<TVertex, TDistance>
{
	/// <summary>Indicates whether the search reached its destination.</summary>
	public bool Found { get; }

	/// <summary>Gets the metric used to rank feature points.</summary>
	public TDistance Distance { get; }

	/// <summary>Gets the path selected by the search.</summary>
	public IReadOnlyList<TVertex> Path { get; }

	/// <summary>Records reachability, path cost and the ordered vertices.</summary>
	public ShortestPathResult(bool found, TDistance distance, IReadOnlyList<TVertex> path)
	{
		Found = found;
		Distance = distance;
		Path = path;
	}
}