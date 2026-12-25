using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Edges;

namespace MathForge.Graphs.Representations;

public sealed class UndirectedGraph<TVertex> : Graph<TVertex, Edge<TVertex>>
    where TVertex : notnull
{
    public override void AddEdge(Edge<TVertex> edge) => AddEdgeCore(edge);

    public void AddEdge(TVertex first, TVertex second)
        => AddEdge(new Edge<TVertex>(first, second));

    protected override bool TryReverseEdge(Edge<TVertex> edge, out Edge<TVertex> reverse)
    {
        reverse = new Edge<TVertex>(edge.Target, edge.Source);
        return true;
    }
}