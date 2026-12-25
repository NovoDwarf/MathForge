using MathForge.Graphs.Edges;
using MathForge.Graphs.Representations;
using Xunit;

namespace MathForge.Tests.Graphs.Representations;

public sealed class DirectedGraph_Mutation_Tests
{
    [Fact]
    public void Graph_RemovesAllReferences_WhenEdgeAndVertexAreRemoved()
    {
        var graph = new DirectedGraph<int>();
        graph.AddEdge(1, 2);
        graph.AddEdge(3, 2);
        graph.AddEdge(2, 4);
        graph.AddEdge(2, 2);

        var removedEdge = graph.RemoveEdge(new Edge<int>(1, 2));
        var removedVertex = graph.RemoveVertex(2);

        Assert.True(removedEdge);
        Assert.True(removedVertex);
        Assert.Equal(3, graph.VertexCount);
        Assert.Empty(graph.Edges);
        Assert.All(graph.Vertices, vertex =>
        {
            Assert.Empty(graph.GetNeighbors(vertex));
            Assert.Empty(graph.GetOutgoingEdges(vertex));
        });
        Assert.Empty(graph.GetOutgoingEdges(2));
    }

    [Fact]
    public void AddEdge_KeepsOppositeDirections_WhenDuplicatesAreIgnored()
    {
        var graph = new DirectedGraph<int>();

        graph.AddEdge(1, 2);
        graph.AddEdge(1, 2);
        graph.AddEdge(2, 1);

        Assert.Equal(2, graph.EdgeCount);
        Assert.Equal(new Edge<int>(1, 2), Assert.Single(graph.GetOutgoingEdges(1)));
        Assert.Equal(new Edge<int>(2, 1), Assert.Single(graph.GetOutgoingEdges(2)));
    }
}