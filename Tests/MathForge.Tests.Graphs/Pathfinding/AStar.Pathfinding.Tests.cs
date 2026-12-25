using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Edges;
using MathForge.Graphs.Representations;
using MathForge.Graphs.Pathfinding;
using Xunit;

namespace MathForge.Tests.Graphs.Pathfinding;

public sealed class AStar_Pathfinding_Tests
{
    [Fact]
    public void FindPath_ReturnsCheapestPath_WhenHeuristicIsAdmissible()
    {
        var graph = new WeightedDirectedGraph<int, double>();
        graph.AddEdge(1, 3, 10);
        graph.AddEdge(1, 2, 2);
        graph.AddEdge(2, 3, 3);
        var search = new AStar<int>(graph, (vertex, goal) => vertex == goal ? 0 : 1);

        var result = search.FindPath(1, 3);

        Assert.True(result.Found);
        Assert.Equal(5, result.Distance);
        Assert.Equal([1, 2, 3], result.Path);
    }

    [Fact]
    public void FindPath_RejectsWeight_WhenNegativeEdgeIsEncountered()
    {
        var graph = new WeightedDirectedGraph<int, double>();
        graph.AddEdge(1, 2, -1);
        var search = new AStar<int>(graph, (_, _) => 0);

        var error = Record.Exception(() => search.FindPath(1, 2));

        Assert.IsType<InvalidOperationException>(error);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(-1)]
    public void FindPath_RejectsHeuristic_WhenEstimateIsInvalid(double heuristic)
    {
        var graph = new WeightedDirectedGraph<int, double>();
        var search = new AStar<int>(graph, (_, _) => heuristic);

        var error = Record.Exception(() => search.FindPath(1, 2));

        Assert.IsType<InvalidOperationException>(error);
    }
    [Fact]
    public void FindPath_RejectsDistance_WhenSumOverflows()
    {
        var graph = new WeightedDirectedGraph<int, double>();
        graph.AddEdge(1, 2, double.MaxValue);
        graph.AddEdge(2, 3, double.MaxValue);
        var search = new AStar<int>(graph, (_, _) => 0);

        var error = Record.Exception(() => search.FindPath(1, 3));

        Assert.IsType<ArithmeticException>(error);
    }

    [Fact]
    public void FindPath_RejectsWeight_WhenExternalGraphReturnsNonFiniteValue()
    {
        var graph = new NonFiniteGraph();
        var search = new AStar<int>(graph, (_, _) => 0);

        var error = Record.Exception(() => search.FindPath(1, 2));

        Assert.IsType<InvalidOperationException>(error);
    }

    private sealed class NonFiniteGraph : IGraph<int, WeightedEdge<int, double>>
    {
        public IEnumerable<int> Vertices => [1, 2];

        public IEnumerable<WeightedEdge<int, double>> Edges => [new(1, 2, double.NaN)];

        public IEnumerable<int> GetNeighbors(int vertex) => vertex == 1 ? [2] : [];

        public IEnumerable<WeightedEdge<int, double>> GetOutgoingEdges(int vertex) => vertex == 1 ? Edges : [];
    }
}