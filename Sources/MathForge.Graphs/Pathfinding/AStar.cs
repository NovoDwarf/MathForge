using MathForge.Graphs.Abstractions;
using MathForge.Graphs.Edges;
using MathForge.Graphs.Results;
using MathForge.Numerics;

namespace MathForge.Graphs.Pathfinding;

/// <summary>Searches for a minimum-cost path using an estimate of remaining distance.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
public sealed class AStar<TVertex> where TVertex : notnull
{
    private readonly IGraph<TVertex, WeightedEdge<TVertex, double>> _graph;
    private readonly Func<TVertex, TVertex, double> _heuristic;

    /// <summary>Uses the supplied weighted graph and a heuristic estimating the cost to the goal.</summary>
    /// <param name="graph">Graph to search with finite nonnegative edge costs.</param>
    /// <param name="heuristic">Estimated remaining cost between vertices. Use an admissible estimate for optimal paths.</param>
    public AStar(IGraph<TVertex, WeightedEdge<TVertex, double>> graph, Func<TVertex, TVertex, double> heuristic)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(heuristic);
        _graph = graph;
        _heuristic = heuristic;
    }

    /// <summary>Finds a shortest path with finite nonnegative weights and an admissible heuristic.</summary>
    public ShortestPathResult<TVertex, double> FindPath(TVertex start, TVertex goal)
    {
        var openSet = new PriorityQueue<(TVertex Vertex, double Distance), double>();
        var cameFrom = new Dictionary<TVertex, TVertex>();
        var distances = new Dictionary<TVertex, double> { [start] = 0 };
        
        openSet.Enqueue((start, 0), EvaluateHeuristic(start, goal));

        while (openSet.TryDequeue(out var entry, out _))
        {
            var current = entry.Vertex;
          
            if (!NumericUtils.AreEqual(entry.Distance, distances[current]))
                continue;

            if (EqualityComparer<TVertex>.Default.Equals(current, goal))
                return BuildResult(current, start, cameFrom, entry.Distance);

            foreach (var (_, neighbor, weight) in _graph.GetOutgoingEdges(current))
            {
                if (!double.IsFinite(weight) || NumericUtils.LessThan(weight, 0))
                    throw new InvalidOperationException("Pathfinding requires finite nonnegative edge weights.");

                var distance = entry.Distance + weight;
                
                if (!double.IsFinite(distance))
                    throw new ArithmeticException("Path distance exceeded the numeric range.");

                if (distances.TryGetValue(neighbor, out var previous) && NumericUtils.GreaterThanOrEqual(distance, previous))
                    continue;

                var priority = distance + EvaluateHeuristic(neighbor, goal);
               
                if (!double.IsFinite(priority))
                    throw new ArithmeticException("Path priority exceeded the numeric range.");

                distances[neighbor] = distance;
                cameFrom[neighbor] = current;
                openSet.Enqueue((neighbor, distance), priority);
            }
        }

        return new ShortestPathResult<TVertex, double>(false, double.PositiveInfinity, []);
    }

    private double EvaluateHeuristic(TVertex vertex, TVertex goal)
    {
        var value = _heuristic(vertex, goal);
       
        if (!double.IsFinite(value) || NumericUtils.LessThan(value, 0))
            throw new InvalidOperationException("Heuristic must be finite and nonnegative.");

        return value;
    }

    private static ShortestPathResult<TVertex, double> BuildResult(TVertex current, TVertex start, Dictionary<TVertex, TVertex> cameFrom, double distance)
    {
        var path = new List<TVertex> { current };
        
        while (!EqualityComparer<TVertex>.Default.Equals(current, start))
        {
            current = cameFrom[current];
            path.Add(current);
        }
        
        path.Reverse();
        
        return new ShortestPathResult<TVertex, double>(true, distance, path);
    }
}