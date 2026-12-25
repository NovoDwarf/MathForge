using MathForge.Graphs.Representations;
using MathForge.Graphs.Traversal;
using Xunit;

namespace MathForge.Tests.Graphs.Traversal;

public sealed class TopologicalSort_Ordering_Tests
{
    [Fact]
    public void TopologicalSort_RespectsAllDependencies_WhenGraphIsAcyclic()
    {
        var graph = new DirectedGraph<int>();
        graph.AddEdge(1, 3);
        graph.AddEdge(2, 3);
        graph.AddEdge(3, 4);

        var result = TopologicalSort.Sort(graph);
        var order = result.Order.ToList();

        Assert.True(result.IsAcyclic);
        Assert.Equal(4, order.Count);
        Assert.All(graph.Edges, edge => Assert.True(order.IndexOf(edge.Source) < order.IndexOf(edge.Target)));
    }

    [Fact]
    public void TopologicalSort_DetectsCycle_WhenGraphIsCyclic()
    {
        var graph = new DirectedGraph<int>();
        graph.AddEdge(1, 2);
        graph.AddEdge(2, 1);

        var result = TopologicalSort.Sort(graph);

        Assert.False(result.IsAcyclic);
        Assert.Empty(result.Order);
    }
}