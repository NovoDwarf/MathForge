using System.Numerics;
using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Edges;

namespace MathForge.Graphs.Representations;

/// <summary>Allows a weighted connection to be traversed in either direction.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
/// <typeparam name="TWeight">Type of the edge weight.</typeparam>
public sealed class WeightedUndirectedGraph<TVertex, TWeight> : Graph<TVertex, WeightedEdge<TVertex, TWeight>>
    where TVertex : notnull
    where TWeight : INumber<TWeight>
{
    /// <summary>Adds a connection between the supplied endpoints.</summary>
    /// <param name="edge">Connection to add, remove or inspect.</param>
    public override void AddEdge(WeightedEdge<TVertex, TWeight> edge)
    {
        if (!TWeight.IsFinite(edge.Weight))
            throw new ArgumentOutOfRangeException(nameof(edge), "Edge weight must be finite.");

        AddEdgeCore(edge);
    }

    /// <summary>Adds a connection between the supplied endpoints.</summary>
    /// <param name="source">Source vertex.</param>
    /// <param name="target">Destination vertex.</param>
    /// <param name="weight">Cost or label of this connection.</param>
    public void AddEdge(TVertex source, TVertex target, TWeight weight)
        => AddEdge(new WeightedEdge<TVertex, TWeight>(source, target, weight));

    /// <summary>Attempts to construct the opposite orientation of an undirected connection.</summary>
    protected override bool TryReverseEdge(WeightedEdge<TVertex, TWeight> edge, out WeightedEdge<TVertex, TWeight> reverse)
    {
        reverse = new WeightedEdge<TVertex, TWeight>(edge.Target, edge.Source, edge.Weight);
        return true;
    }
}