using MathForge.Graphs.Representations;
using MathForge.Graphs.Traversal;
using Xunit;

namespace MathForge.Tests.Graphs.Traversal;

public sealed class DepthFirstSearch_Traversal_Tests
{
    [Fact]
    public void DepthFirstSearch_RecordsTreeWithoutRevisitingVertices_WhenGraphHasCycles()
    {
        var graph = new DirectedGraph<int>();
        graph.AddEdge(1, 2);
        graph.AddEdge(2, 3);
        graph.AddEdge(3, 1);
        graph.AddVertex(4);

        var result = DepthFirstSearch.Traverse(graph, 1);

        Assert.Equal([1, 2, 3], result.Order);
        Assert.Equal(1, result.Parents[2]);
        Assert.Equal(2, result.Parents[3]);
        Assert.False(result.Parents.ContainsKey(1));
    }
}