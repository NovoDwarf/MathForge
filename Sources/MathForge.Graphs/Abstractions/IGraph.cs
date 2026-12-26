namespace MathForge.Graphs.Abstractions;

/// <summary>Exposes vertices, edges and outgoing adjacency for traversal.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
/// <typeparam name="TEdge">Edge representation containing the endpoints.</typeparam>
public interface IGraph<TVertex, TEdge>
{
	/// <summary>Enumerates the vertices in the graph.</summary>
	public IEnumerable<TVertex> Vertices { get; }

	/// <summary>Enumerates the stored edges.</summary>
	public IEnumerable<TEdge> Edges { get; }

	/// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
	/// <param name="vertex">Vertex whose membership or adjacency is queried.</param>
	public IEnumerable<TVertex> GetNeighbors(TVertex vertex);

	/// <summary>Enumerates edges leaving the given vertex.</summary>
	/// <param name="vertex">Vertex whose membership or adjacency is queried.</param>
	public IEnumerable<TEdge> GetOutgoingEdges(TVertex vertex);
}