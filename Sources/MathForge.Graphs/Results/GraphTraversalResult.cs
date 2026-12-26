namespace MathForge.Graphs.Results;

/// <summary>Records visit order and the parent links of a traversal.</summary>
/// <typeparam name="T">Type identifying a vertex.</typeparam>
public sealed class GraphTraversalResult<T>
{
	/// <summary>Gets the vertices in the order produced by the algorithm.</summary>
	public IReadOnlyList<T> Order { get; }

	/// <summary>Maps discovered vertices to their predecessors in the traversal tree.</summary>
	public IReadOnlyDictionary<T, T?> Parents { get; }

	/// <summary>Associates the visit order with the predecessor map.</summary>
	public GraphTraversalResult(IReadOnlyList<T> order, IReadOnlyDictionary<T, T?> parents)
	{
		Order = order;
		Parents = parents;
	}
}