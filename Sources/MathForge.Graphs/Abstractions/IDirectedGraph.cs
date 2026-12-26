namespace MathForge.Graphs.Abstractions;

/// <summary>Marks a graph whose edges are traversed from source to target.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
/// <typeparam name="TEdge">Edge representation containing the endpoints.</typeparam>
public interface IDirectedGraph<TVertex, TEdge> : IGraph<TVertex, TEdge> where TEdge : IEdge<TVertex>;