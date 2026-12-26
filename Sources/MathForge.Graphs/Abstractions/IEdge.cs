namespace MathForge.Graphs.Abstractions;

/// <summary>Defines the endpoints of an edge in traversal order.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
public interface IEdge<TVertex>
{
	/// <summary>Gets the vertex from which traversal starts.</summary>
	TVertex Source { get; }

	/// <summary>Gets the destination vertex.</summary>
	TVertex Target { get; }
}