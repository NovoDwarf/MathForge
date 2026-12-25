using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Edges;
using MathForge.Graphs.Results;

namespace MathForge.Graphs.Pathfinding;

public sealed class Dijkstra<TVertex> where TVertex : notnull
{
    private readonly AStar<TVertex> _search;

    public Dijkstra(IGraph<TVertex, WeightedEdge<TVertex, double>> graph)
        => _search = new AStar<TVertex>(graph, static (_, _) => 0);

    public ShortestPathResult<TVertex, double> FindPath(TVertex start, TVertex goal)
        => _search.FindPath(start, goal);
}