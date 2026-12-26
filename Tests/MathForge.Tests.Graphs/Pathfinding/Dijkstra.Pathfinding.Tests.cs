using MathForge.Graphs.Representations;
using MathForge.Graphs.Pathfinding;
using Xunit;

namespace MathForge.Tests.Graphs.Pathfinding;

public sealed class Dijkstra_Pathfinding_Tests
{
    [Fact]
    public void FindPath_UsesCheapestParallelEdge_WhenTraversingUndirectedGraphInReverse()
    {
        var graph = new WeightedUndirectedGraph<int, double>();
        graph.AddEdge(1, 2, 10);
        graph.AddEdge(1, 2, 2);
        graph.AddEdge(2, 3, 3);
        var search = new Dijkstra<int>(graph);

        var result = search.FindPath(3, 1);

        Assert.True(result.Found);
        Assert.Equal(5, result.Distance);
        Assert.Equal([3, 2, 1], result.Path);
    }

    [Fact]
    public void FindPath_ReturnsInfinityAndEmptyPath_WhenGoalIsUnreachable()
    {
        var graph = new WeightedDirectedGraph<int, double>();
        graph.AddEdge(1, 2, 1);
        graph.AddVertex(3);
        var search = new Dijkstra<int>(graph);

        var result = search.FindPath(1, 3);

        Assert.False(result.Found);
        Assert.Equal(double.PositiveInfinity, result.Distance);
        Assert.Empty(result.Path);
    }

    [Fact]
    public void FindPath_ReturnsZeroDistance_WhenStartEqualsGoal()
    {
        var graph = new WeightedDirectedGraph<int, double>();
        graph.AddVertex(1);
        var search = new Dijkstra<int>(graph);

        var result = search.FindPath(1, 1);

        Assert.True(result.Found);
        Assert.Equal(0, result.Distance);
        Assert.Equal(1, Assert.Single(result.Path));
    }
}