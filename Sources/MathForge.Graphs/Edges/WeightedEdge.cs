using MathForge.Graphs.Abstractions;

namespace MathForge.Graphs.Edges;

public readonly record struct WeightedEdge<TVertex, TWeight>(TVertex Source, TVertex Target, TWeight Weight) : IEdge<TVertex>;