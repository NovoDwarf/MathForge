using MathForge.Graphs;
using MathForge.Graphs.Entities;

namespace MathForge.Tests.Graphs;

public sealed class DirectedGraphTests
{
    [Fact]
    public void AddVertex_ShouldAddVertex()
    {
        var graph = new DirectedGraph<string>();

        graph.AddVertex("A");

        Assert.Contains("A", graph.Vertices);
        Assert.Equal(1, graph.VertexCount);
    }

    [Fact]
    public void AddEdge_ShouldAddVerticesAndEdge()
    {
        var graph = new DirectedGraph<string>();

        graph.AddEdge("A", "B");

        Assert.Contains("A", graph.Vertices);
        Assert.Contains("B", graph.Vertices);
        Assert.Contains(new Edge<string>("A", "B"), graph.Edges);
    }

    [Fact]
    public void GetNeighbors_ShouldReturnOutgoingVertices()
    {
        var graph = new DirectedGraph<string>();

        graph.AddEdge("A", "B");
        graph.AddEdge("A", "C");
        graph.AddEdge("B", "D");

        var neighbors = graph.GetNeighbors("A").ToArray();

        Assert.Equal(2, neighbors.Length);
        Assert.Contains("B", neighbors);
        Assert.Contains("C", neighbors);
        Assert.DoesNotContain("D", neighbors);
    }

    [Fact]
    public void AddDuplicateEdge_ShouldNotAddDuplicate()
    {
        var graph = new DirectedGraph<string>();

        graph.AddEdge("A", "B");
        graph.AddEdge("A", "B");

        Assert.Equal(1, graph.EdgeCount);
        Assert.Single(graph.GetNeighbors("A"));
    }

    [Fact]
    public void RemoveEdge_ShouldRemoveEdge()
    {
        var graph = new DirectedGraph<string>();

        var edge = new Edge<string>("A", "B");

        graph.AddEdge(edge);

        var removed = graph.RemoveEdge(edge);

        Assert.True(removed);
        Assert.DoesNotContain(edge, graph.Edges);
        Assert.Empty(graph.GetNeighbors("A"));
    }

    [Fact]
    public void RemoveVertex_ShouldRemoveVertexAndConnectedEdges()
    {
        var graph = new DirectedGraph<string>();

        graph.AddEdge("A", "B");
        graph.AddEdge("B", "C");
        graph.AddEdge("C", "D");

        var removed = graph.RemoveVertex("B");

        Assert.True(removed);

        Assert.DoesNotContain("B", graph.Vertices);
        Assert.DoesNotContain(new Edge<string>("A", "B"), graph.Edges);
        Assert.DoesNotContain(new Edge<string>("B", "C"), graph.Edges);
        Assert.DoesNotContain("B", graph.GetNeighbors("A"));
    }

    [Fact]
    public void RemoveMissingVertex_ShouldReturnFalse()
    {
        var graph = new DirectedGraph<string>();

        var removed = graph.RemoveVertex("A");

        Assert.False(removed);
    }

    [Fact]
    public void RemoveMissingEdge_ShouldReturnFalse()
    {
        var graph = new DirectedGraph<string>();

        var edge = new Edge<string>("A", "B");

        var removed = graph.RemoveEdge(edge);

        Assert.False(removed);
    }
}