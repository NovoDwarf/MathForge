using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Results;

namespace MathForge.Graphs.Traversal;

public static class BreadthFirstSearch
{
    public static GraphTraversalResult<TVertex> Traverse<TVertex, TEdge>(IGraph<TVertex, TEdge> graph, TVertex start)
        where TVertex : notnull where TEdge : IEdge<TVertex>
    {
        ArgumentNullException.ThrowIfNull(graph);
        var visited = new HashSet<TVertex> { start };
        var parents = new Dictionary<TVertex, TVertex?>();
        var order = new List<TVertex>();
        var queue = new Queue<TVertex>();
        queue.Enqueue(start);
        while (queue.TryDequeue(out var current))
        {
            order.Add(current);
            foreach (var neighbor in graph.GetNeighbors(current))
            {
                if (!visited.Add(neighbor))
                    continue;
                parents[neighbor] = current;
                queue.Enqueue(neighbor);
            }
        }
        return new GraphTraversalResult<TVertex>(order, parents);
    }
}