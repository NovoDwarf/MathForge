namespace MathForge.Graphs.Results;

/// <summary>Reports the vertex ordering obtained by removing vertices with no incoming edges.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
public sealed class TopologicalSortResult<TVertex>
{
	/// <summary>Indicates whether every vertex could be placed in topological order.</summary>
	public bool IsAcyclic { get; }

	/// <summary>Gets the vertices in the order produced by the algorithm.</summary>
	public IReadOnlyList<TVertex> Order { get; }

	/// <summary>Stores the resulting order and whether the graph is acyclic.</summary>
	public TopologicalSortResult(bool isAcyclic, IReadOnlyList<TVertex> order)
	{
		IsAcyclic = isAcyclic;
		Order = order;
	}
}