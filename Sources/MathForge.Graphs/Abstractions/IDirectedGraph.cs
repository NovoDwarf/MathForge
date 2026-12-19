namespace MathForge.Graphs.Abstractions;

public interface IDirectedGraph<TVertex, TEdge> : IGraph<TVertex, TEdge> where TEdge : IEdge<TVertex>;