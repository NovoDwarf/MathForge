using MathForge.Graphs;
using MathForge.Graphs.Entities;

namespace MathForge.Tests.Graphs;

public sealed class TopologicalSortTests
{
	[Fact]
	public void Sort_ShouldReturnValidTopologicalOrder()
	{
		var graph = new DirectedGraph<string>();

		graph.AddEdge("A", "B");
		graph.AddEdge("A", "C");
		graph.AddEdge("B", "D");
		graph.AddEdge("C", "D");

		var result = TopologicalSort.Sort(graph);

		Assert.True(result.IsAcyclic);
		Assert.Equal(4, result.Order.Count);

		AssertBefore(result.Order, "A", "B");
		AssertBefore(result.Order, "A", "C");
		AssertBefore(result.Order, "B", "D");
		AssertBefore(result.Order, "C", "D");
	}

	[Fact]
	public void Sort_ShouldDetectCycle()
	{
		var graph = new DirectedGraph<string>();

		graph.AddEdge("A", "B");
		graph.AddEdge("B", "C");
		graph.AddEdge("C", "A");

		var result = TopologicalSort.Sort(graph);

		Assert.False(result.IsAcyclic);
		Assert.True(result.Order.Count < graph.VertexCount);
	}

	[Fact]
	public void Sort_ShouldHandleIndependentVertices()
	{
		var graph = new DirectedGraph<string>();

		graph.AddVertex("A");
		graph.AddVertex("B");
		graph.AddVertex("C");

		var result = TopologicalSort.Sort(graph);

		Assert.True(result.IsAcyclic);
		Assert.Equal(3, result.Order.Count);
	}

	[Fact]
	public void Sort_ShouldHandleSingleVertex()
	{
		var graph = new DirectedGraph<string>();

		graph.AddVertex("A");

		var result = TopologicalSort.Sort(graph);

		Assert.True(result.IsAcyclic);
		Assert.Single(result.Order);
		Assert.Equal("A", result.Order[0]);
	}

	[Fact]
	public void Sort_ShouldHandleEmptyGraph()
	{
		var graph = new DirectedGraph<string>();

		var result = TopologicalSort.Sort(graph);

		Assert.True(result.IsAcyclic);
		Assert.Empty(result.Order);
	}

	private static void AssertBefore<T>(IReadOnlyList<T> order, T first, T second)
	{
		var firstIndex = FindIndex(order, first);
		var secondIndex = FindIndex(order, second);

		Assert.True(firstIndex >= 0, $"Vertex '{first}' was not found.");
		Assert.True(secondIndex >= 0, $"Vertex '{second}' was not found.");
		Assert.True(firstIndex < secondIndex, $"Expected '{first}' to appear before '{second}'.");
	}

	private static int FindIndex<T>(IReadOnlyList<T> items, T value)
	{
		for (var i = 0; i < items.Count; i++)
		{
			if (EqualityComparer<T>.Default.Equals(items[i], value))
				return i;
		}

		return -1;
	}
}