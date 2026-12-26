using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Results;

namespace MathForge.Graphs.Traversal;

/// <summary>Identifies maximal sets of vertices reachable from one another.</summary>
public static class StronglyConnectedComponents
{
    /// <summary>Finds strongly connected components using iterative Kosaraju traversal.</summary>
    public static StronglyConnectedComponentsResult<TVertex> Find<TVertex, TEdge>(IGraph<TVertex, TEdge> graph)
        where TVertex : notnull where TEdge : IEdge<TVertex>
    {
        ArgumentNullException.ThrowIfNull(graph);
        var vertices = graph.Vertices.ToArray();
        var reverse = vertices.ToDictionary(static vertex => vertex, static _ => new List<TVertex>());
        foreach (var vertex in vertices)
        foreach (var neighbor in graph.GetNeighbors(vertex))
            reverse[neighbor].Add(vertex);

        var visited = new HashSet<TVertex>();
        var order = new List<TVertex>();
        foreach (var vertex in vertices)
        {
            if (!visited.Add(vertex))
                continue;

            var stack = new Stack<(TVertex Vertex, IEnumerator<TVertex> Neighbors)>();
            stack.Push((vertex, graph.GetNeighbors(vertex).GetEnumerator()));
            try
            {
                while (stack.TryPeek(out var frame))
                {
                    if (!frame.Neighbors.MoveNext())
                    {
                        order.Add(frame.Vertex);
                        stack.Pop().Neighbors.Dispose();
                        continue;
                    }
                    var neighbor = frame.Neighbors.Current;
                    if (visited.Add(neighbor))
                        stack.Push((neighbor, graph.GetNeighbors(neighbor).GetEnumerator()));
                }
            }
            finally
            {
                foreach (var frame in stack)
                    frame.Neighbors.Dispose();
            }
        }

        visited.Clear();
        var result = new List<IReadOnlySet<TVertex>>();
        for (var index = order.Count - 1; index >= 0; index--)
        {
            var start = order[index];
            if (!visited.Add(start))
                continue;
            var component = new HashSet<TVertex> { start };
            var stack = new Stack<TVertex>();
            stack.Push(start);
            while (stack.TryPop(out var current))
            foreach (var neighbor in reverse[current])
            {
                if (!visited.Add(neighbor))
                    continue;
                component.Add(neighbor);
                stack.Push(neighbor);
            }
            result.Add(component);
        }
        return new StronglyConnectedComponentsResult<TVertex>(result);
    }
}