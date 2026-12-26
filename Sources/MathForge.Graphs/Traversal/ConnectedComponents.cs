using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Results;

namespace MathForge.Graphs.Traversal;

/// <summary>Partitions a graph into sets of connected vertices.</summary>
public static class ConnectedComponents
{
    /// <summary>Finds weakly connected components; edge direction is ignored.</summary>
    public static ConnectedComponentsResult<TVertex> Find<TVertex, TEdge>(IGraph<TVertex, TEdge> graph)
        where TVertex : notnull where TEdge : IEdge<TVertex>
    {
        ArgumentNullException.ThrowIfNull(graph);
        var neighbors = graph.Vertices.ToDictionary(static vertex => vertex, static _ => new HashSet<TVertex>());
        foreach (var edge in graph.Edges)
        {
            neighbors[edge.Source].Add(edge.Target);
            neighbors[edge.Target].Add(edge.Source);
        }

        var visited = new HashSet<TVertex>();
        var result = new List<IReadOnlySet<TVertex>>();
        foreach (var start in neighbors.Keys)
        {
            if (!visited.Add(start))
                continue;
            var component = new HashSet<TVertex> { start };
            var stack = new Stack<TVertex>();
            stack.Push(start);
            while (stack.TryPop(out var current))
            foreach (var neighbor in neighbors[current])
            {
                if (!visited.Add(neighbor))
                    continue;
                component.Add(neighbor);
                stack.Push(neighbor);
            }
            result.Add(component);
        }
        return new ConnectedComponentsResult<TVertex>(result);
    }
}