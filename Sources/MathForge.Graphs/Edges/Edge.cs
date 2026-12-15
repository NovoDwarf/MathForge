using MathForge.Graphs.Abstractions;

namespace MathForge.Graphs.Edges;

public readonly record struct Edge<TVertex>(TVertex Source, TVertex Target) : IEdge<TVertex>;