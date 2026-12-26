using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Edges;

namespace MathForge.Graphs.Representations;

/// <summary>Stores oriented edges between vertices.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
public sealed class DirectedGraph<TVertex> : Graph<TVertex, Edge<TVertex>>, IDirectedGraph<TVertex, Edge<TVertex>>
    where TVertex : notnull
{
    /// <summary>Adds a connection between the supplied endpoints.</summary>
    /// <param name="edge">Connection to add, remove or inspect.</param>
    public override void AddEdge(Edge<TVertex> edge) => AddEdgeCore(edge);

    /// <summary>Adds a connection between the supplied endpoints.</summary>
    /// <param name="source">Source vertex.</param>
    /// <param name="target">Destination vertex.</param>
    public void AddEdge(TVertex source, TVertex target)
        => AddEdge(new Edge<TVertex>(source, target));

}