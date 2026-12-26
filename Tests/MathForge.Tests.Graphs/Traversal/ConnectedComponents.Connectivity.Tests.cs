using MathForge.Graphs.Representations;
using MathForge.Graphs.Traversal;
using Xunit;

namespace MathForge.Tests.Graphs.Traversal;

public sealed class ConnectedComponents_Connectivity_Tests
{
    [Fact]
    public void ConnectedComponents_FindsWeakComponents_WhenIsolatedVerticesExist()
    {
        var graph = new DirectedGraph<int>();
        graph.AddEdge(2, 1);
        graph.AddEdge(4, 3);
        graph.AddVertex(5);

        var result = ConnectedComponents.Find(graph);

        Assert.Equal(3, result.Count);
        Assert.Contains(result.Components, set => set.SetEquals([1, 2]));
        Assert.Contains(result.Components, set => set.SetEquals([3, 4]));
        Assert.Contains(result.Components, set => set.SetEquals([5]));
    }
}