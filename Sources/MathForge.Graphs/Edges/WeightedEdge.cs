using MathForge.Graphs.Abstractions;

namespace MathForge.Graphs.Edges;

/// <summary>Connects two vertices with an associated weight.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
/// <typeparam name="TWeight">Type of the edge weight.</typeparam>
/// <param name="Source">Starting vertex.</param>
/// <param name="Target">Destination vertex.</param>
/// <param name="Weight">Weight assigned to the connection.</param>
public readonly record struct WeightedEdge<TVertex, TWeight>(TVertex Source, TVertex Target, TWeight Weight) : IEdge<TVertex>;