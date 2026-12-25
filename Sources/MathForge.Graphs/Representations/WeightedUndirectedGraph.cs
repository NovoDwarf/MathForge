using System.Numerics;
using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Edges;

namespace MathForge.Graphs.Representations;

public sealed class WeightedUndirectedGraph<TVertex, TWeight> : Graph<TVertex, WeightedEdge<TVertex, TWeight>>
    where TVertex : notnull
    where TWeight : INumber<TWeight>
{
    public override void AddEdge(WeightedEdge<TVertex, TWeight> edge)
    {
        if (!TWeight.IsFinite(edge.Weight))
            throw new ArgumentOutOfRangeException(nameof(edge), "Edge weight must be finite.");

        AddEdgeCore(edge);
    }

    public void AddEdge(TVertex source, TVertex target, TWeight weight)
        => AddEdge(new WeightedEdge<TVertex, TWeight>(source, target, weight));

    protected override bool TryReverseEdge(WeightedEdge<TVertex, TWeight> edge, out WeightedEdge<TVertex, TWeight> reverse)
    {
        reverse = new WeightedEdge<TVertex, TWeight>(edge.Target, edge.Source, edge.Weight);
        return true;
    }
}