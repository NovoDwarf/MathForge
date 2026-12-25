using MathForge.Graphs.Representations;
using MathForge.Graphs.Traversal;
using Xunit;

namespace MathForge.Tests.Graphs.Traversal;

public sealed class StronglyConnectedComponents_Connectivity_Tests
{
    [Fact]
    public void StronglyConnectedComponents_KeepsComponentsSeparate_WhenBridgeIsOneWay()
    {
        var graph = new DirectedGraph<int>();
        graph.AddEdge(1, 2);
        graph.AddEdge(2, 1);
        graph.AddEdge(2, 3);
        graph.AddEdge(3, 4);
        graph.AddEdge(4, 3);
        graph.AddVertex(5);

        var result = StronglyConnectedComponents.Find(graph);

        Assert.Equal(3, result.Count);
        Assert.Contains(result.Components, set => set.SetEquals([1, 2]));
        Assert.Contains(result.Components, set => set.SetEquals([3, 4]));
        Assert.Contains(result.Components, set => set.SetEquals([5]));
    }
}