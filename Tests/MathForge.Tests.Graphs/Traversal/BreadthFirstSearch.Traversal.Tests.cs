using MathForge.Graphs.Representations;
using MathForge.Graphs.Traversal;
using Xunit;

namespace MathForge.Tests.Graphs.Traversal;

public sealed class BreadthFirstSearch_Traversal_Tests
{
    [Fact]
    public void BreadthFirstSearch_RecordsShortestTreeParents_WhenTraversingLevels()
    {
        var graph = new DirectedGraph<int>();
        graph.AddEdge(1, 2);
        graph.AddEdge(1, 3);
        graph.AddEdge(2, 4);
        graph.AddEdge(4, 1);
        graph.AddVertex(5);

        var result = BreadthFirstSearch.Traverse(graph, 1);

        Assert.Equal(4, result.Order.Count);
        Assert.Equal(1, result.Order[0]);
        Assert.Equal(4, result.Order[3]);
        Assert.Equal([2, 3], result.Order.Skip(1).Take(2).Order());
        Assert.Equal(2, result.Parents[4]);
        Assert.False(result.Parents.ContainsKey(1));
    }
}