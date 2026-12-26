using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Results;

namespace MathForge.Graphs.Traversal;

/// <summary>Orders vertices so that each source precedes its targets in an acyclic graph.</summary>
public static class TopologicalSort
{
	/// <summary>Builds a topological ordering and reports whether a cycle prevented completion.</summary>
	/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
	/// <typeparam name="TEdge">Edge representation containing the endpoints.</typeparam>
	/// <param name="graph">Graph to search with finite nonnegative edge costs.</param>
	public static TopologicalSortResult<TVertex> Sort<TVertex, TEdge>(IGraph<TVertex, TEdge> graph) where TEdge : IEdge<TVertex> where TVertex : notnull
	{
		var inDegree = new Dictionary<TVertex, int>();

		foreach (var vertex in graph.Vertices)
			inDegree[vertex] = 0;

		foreach (var vertex in graph.Vertices)
		foreach (var neighbor in graph.GetNeighbors(vertex))
			inDegree[neighbor]++;

		var queue = new Queue<TVertex>(inDegree.Where(static x => x.Value == 0).Select(static x => x.Key));
		var order = new List<TVertex>(inDegree.Count);

		while (queue.Count > 0)
		{
			var vertex = queue.Dequeue();

			order.Add(vertex);

			foreach (var neighbor in graph.GetNeighbors(vertex))
			{
				inDegree[neighbor]--;

				if (inDegree[neighbor] == 0)
					queue.Enqueue(neighbor);
			}
		}

		return new TopologicalSortResult<TVertex>(order.Count == inDegree.Count, order);
	}
}