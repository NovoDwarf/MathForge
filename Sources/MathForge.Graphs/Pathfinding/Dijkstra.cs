using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Edges;
using MathForge.Graphs.Results;

namespace MathForge.Graphs.Pathfinding;

/// <summary>Finds shortest paths with nonnegative edge costs.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
public sealed class Dijkstra<TVertex> where TVertex : notnull
{
    private readonly AStar<TVertex> _search;

    /// <summary>Configures shortest-path searches on the supplied weighted graph.</summary>
    /// <param name="graph">Graph to search with finite nonnegative edge costs.</param>
    public Dijkstra(IGraph<TVertex, WeightedEdge<TVertex, double>> graph)
        => _search = new AStar<TVertex>(graph, static (_, _) => 0);

    /// <summary>Finds a minimum-cost path between the requested vertices using finite nonnegative edge weights.</summary>
    /// <param name="start">Starting vertex.</param>
    /// <param name="goal">Destination vertex.</param>
    public ShortestPathResult<TVertex, double> FindPath(TVertex start, TVertex goal)
        => _search.FindPath(start, goal);
}