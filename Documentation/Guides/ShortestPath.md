# Find a shortest path

Find the minimum-cost route from vertex A to vertex C in an undirected weighted graph. The direct edge costs 8; traveling through B costs 2 + 3 = 5.

**Package:** MathForge.Graphs

## Construct the graph and search

```csharp
using MathForge.Graphs.Pathfinding;
using MathForge.Graphs.Representations;
```

Use a [WeightedUndirectedGraph&lt;TVertex, TWeight&gt;](xref:MathForge.Graphs.Representations.WeightedUndirectedGraph%602). Adding an edge inserts missing endpoints. Then run [Dijkstra&lt;TVertex&gt;](xref:MathForge.Graphs.Pathfinding.Dijkstra%601).

[!code-csharp[](../examples/Program.cs#ShortestPath)]

The result reports `Found == true`, `Distance == 5` and the path A, B, C. Always check `Found` before using the path: an unreachable destination has positive infinite distance and an empty path.

## Algorithm assumptions

Examined edge weights must be finite and nonnegative. Dijkstra stops at the goal and does not validate unrelated edges. The weighted representation itself permits negative finite weights; that does not make negative-weight paths valid inputs to this algorithm.

For a goal-directed search, [AStar&lt;TVertex&gt;](xref:MathForge.Graphs.Pathfinding.AStar%601) also accepts an admissible heuristic. See [graph semantics](../concepts/Graphs.md) for edge identity, mutation and algorithm selection.
