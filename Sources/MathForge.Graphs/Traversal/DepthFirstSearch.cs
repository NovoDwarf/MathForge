using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Results;

namespace MathForge.Graphs.Traversal;

public static class DepthFirstSearch
{
    public static GraphTraversalResult<TVertex> Traverse<TVertex, TEdge>(IGraph<TVertex, TEdge> graph, TVertex start)
        where TVertex : notnull where TEdge : IEdge<TVertex>
    {
        ArgumentNullException.ThrowIfNull(graph);
        var visited = new HashSet<TVertex>();
        var parents = new Dictionary<TVertex, TVertex?>();
        var order = new List<TVertex> { start };
        visited.Add(start);
        var stack = new Stack<(TVertex Vertex, IEnumerator<TVertex> Neighbors)>();
        stack.Push((start, graph.GetNeighbors(start).GetEnumerator()));
        try
        {
            while (stack.TryPeek(out var frame))
            {
                if (!frame.Neighbors.MoveNext())
                {
                    stack.Pop().Neighbors.Dispose();
                    continue;
                }

                var neighbor = frame.Neighbors.Current;
                if (!visited.Add(neighbor))
                    continue;

                parents[neighbor] = frame.Vertex;
                order.Add(neighbor);
                stack.Push((neighbor, graph.GetNeighbors(neighbor).GetEnumerator()));
            }
        }
        finally
        {
            foreach (var frame in stack)
                frame.Neighbors.Dispose();
        }
        return new GraphTraversalResult<TVertex>(order, parents);
    }
}