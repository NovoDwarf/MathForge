using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Edges;

namespace MathForge.Graphs.Representations;

/// <summary>Allows each connection to be traversed from either endpoint.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
public sealed class UndirectedGraph<TVertex> : Graph<TVertex, Edge<TVertex>>
    where TVertex : notnull
{
    /// <summary>Adds a connection between the supplied endpoints.</summary>
    /// <param name="edge">Connection to add, remove or inspect.</param>
    public override void AddEdge(Edge<TVertex> edge) => AddEdgeCore(edge);

    /// <summary>Adds a connection between the supplied endpoints.</summary>
    /// <param name="first">First endpoint.</param>
    /// <param name="second">Second endpoint.</param>
    public void AddEdge(TVertex first, TVertex second)
        => AddEdge(new Edge<TVertex>(first, second));

    /// <summary>Attempts to construct the opposite orientation of an undirected connection.</summary>
    protected override bool TryReverseEdge(Edge<TVertex> edge, out Edge<TVertex> reverse)
    {
        reverse = new Edge<TVertex>(edge.Target, edge.Source);
        return true;
    }
}