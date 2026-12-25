using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Edges;

namespace MathForge.Graphs.Representations;

public sealed class DirectedGraph<TVertex> : Graph<TVertex, Edge<TVertex>>, IDirectedGraph<TVertex, Edge<TVertex>>
    where TVertex : notnull
{
    public override void AddEdge(Edge<TVertex> edge) => AddEdgeCore(edge);

    public void AddEdge(TVertex source, TVertex target)
        => AddEdge(new Edge<TVertex>(source, target));

}