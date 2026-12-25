using MathForge.Graphs.Edges;
using MathForge.Graphs.Representations;
using Xunit;

namespace MathForge.Tests.Graphs.Representations;

public sealed class WeightedUndirectedGraph_Mutation_Tests
{
    [Fact]
    public void Graph_RetainsNeighbor_WhileParallelEdgesRemain()
    {
        var graph = new WeightedUndirectedGraph<int, double>();
        graph.AddEdge(1, 2, 3);
        graph.AddEdge(1, 2, 5);
        graph.AddEdge(2, 1, 5);

        var removed = graph.RemoveEdge(new WeightedEdge<int, double>(2, 1, 3));

        Assert.True(removed);
        Assert.Equal(1, graph.EdgeCount);
        Assert.Equal(5, Assert.Single(graph.GetOutgoingEdges(1)).Weight);
        Assert.Equal(2, Assert.Single(graph.GetNeighbors(1)));
        Assert.Equal(1, Assert.Single(graph.GetOutgoingEdges(2)).Target);
    }

    [Fact]
    public void RemoveVertex_RemovesAllIncidentEdges_WhenParallelEdgesAndSelfLoopsExist()
    {
        var graph = new WeightedUndirectedGraph<int, int>();
        graph.AddEdge(1, 2, 4);
        graph.AddEdge(1, 2, 7);
        graph.AddEdge(2, 2, 0);

        var removed = graph.RemoveVertex(2);

        Assert.True(removed);
        Assert.Empty(graph.Edges);
        Assert.Empty(graph.GetOutgoingEdges(1));
        Assert.Empty(graph.GetNeighbors(1));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void AddEdge_RejectsBeforeMutation_WhenWeightIsNonFinite(double weight)
    {
        var graph = new WeightedUndirectedGraph<int, double>();

        var error = Record.Exception(() => graph.AddEdge(1, 2, weight));

        Assert.IsType<ArgumentOutOfRangeException>(error);
        Assert.Empty(graph.Vertices);
        Assert.Empty(graph.Edges);
    }
}