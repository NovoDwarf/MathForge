using System.Numerics;
using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Edges;

namespace MathForge.Graphs.Representations;

public sealed class WeightedDirectedGraph<TVertex, TWeight> : Graph<TVertex, WeightedEdge<TVertex, TWeight>>, IDirectedGraph<TVertex, WeightedEdge<TVertex, TWeight>>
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

}