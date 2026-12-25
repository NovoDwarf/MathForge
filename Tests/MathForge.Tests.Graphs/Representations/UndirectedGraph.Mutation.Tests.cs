using MathForge.Graphs.Edges;
using MathForge.Graphs.Representations;
using MathForge.Graphs.Traversal;
using MathForge.Graphs.Pathfinding;
using Xunit;

namespace MathForge.Tests.Graphs.Representations;

public sealed class UndirectedGraph_Mutation_Tests
{
    [Fact]
    public void Graph_IgnoresDuplicateAndOrientsOutgoingEdges_WhenEdgeIsReversed()
    {
        var graph = new UndirectedGraph<int>();

        graph.AddEdge(1, 2);
        graph.AddEdge(2, 1);
        graph.AddEdge(1, 1);

        Assert.Equal(2, graph.EdgeCount);
        Assert.Equal(new Edge<int>(2, 1), Assert.Single(graph.GetOutgoingEdges(2)));
        Assert.Contains(new Edge<int>(1, 1), graph.GetOutgoingEdges(1));
        Assert.Equal(2, graph.GetOutgoingEdges(1).Count());
        Assert.True(graph.ContainsEdge(new Edge<int>(2, 1)));
    }

    [Fact]
    public void Graph_ClearsAdjacency_WhenReversedEdgeAndSelfLoopAreRemoved()
    {
        var graph = new UndirectedGraph<int>();
        graph.AddEdge(1, 2);
        graph.AddEdge(1, 1);

        var reversed = graph.RemoveEdge(new Edge<int>(2, 1));
        var loop = graph.RemoveEdge(new Edge<int>(1, 1));

        Assert.True(reversed);
        Assert.True(loop);
        Assert.Empty(graph.Edges);
        Assert.Empty(graph.GetNeighbors(1));
        Assert.Empty(graph.GetNeighbors(2));
        Assert.Empty(graph.GetOutgoingEdges(1));
        Assert.Empty(graph.GetOutgoingEdges(2));
    }
}