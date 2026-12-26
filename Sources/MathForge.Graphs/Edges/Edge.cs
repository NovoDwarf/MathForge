using MathForge.Graphs.Abstractions;

namespace MathForge.Graphs.Edges;

/// <summary>Connects a source vertex to a target vertex.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
/// <param name="Source">Starting vertex.</param>
/// <param name="Target">Destination vertex.</param>
public readonly record struct Edge<TVertex>(TVertex Source, TVertex Target) : IEdge<TVertex>;