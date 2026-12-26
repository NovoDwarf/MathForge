namespace MathForge.Graphs.Abstractions;

/// <summary>Supports adding and removing vertices and edges.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
/// <typeparam name="TEdge">Edge representation containing the endpoints.</typeparam>
public interface IMutableGraph<TVertex, TEdge> : IGraph<TVertex, TEdge>
{
	/// <summary>Registers a vertex, leaving an existing vertex unchanged.</summary>
	/// <param name="vertex">Vertex whose membership or adjacency is queried.</param>
	public void AddVertex(TVertex vertex);

	/// <summary>Adds a connection between the supplied endpoints.</summary>
	/// <param name="edge">Connection to add, remove or inspect.</param>
	public void AddEdge(TEdge edge);

	/// <summary>Removes the vertex and its incident edges.</summary>
	/// <param name="vertex">Vertex whose membership or adjacency is queried.</param>
	public bool RemoveVertex(TVertex vertex);

	/// <summary>Removes the specified connection from the graph.</summary>
	/// <param name="edge">Connection to add, remove or inspect.</param>
	public bool RemoveEdge(TEdge edge);
}