# MathForge.Graphs

Mutable graph structures and algorithms for traversal, connectivity, ordering and weighted shortest paths. Directed and undirected graph representations support vertex and edge mutation; the shortest-path algorithms require finite non-negative double weights.

## Selected APIs

- **Representations** - `DirectedGraph<TVertex>`, `UndirectedGraph<TVertex>`, `WeightedDirectedGraph<TVertex, TWeight>`, `WeightedUndirectedGraph<TVertex, TWeight>`
- **Edges** - `Edge<TVertex>`, `WeightedEdge<TVertex, TWeight>`
- **Traversal** - `BreadthFirstSearch`, `DepthFirstSearch`, `TopologicalSort`
- **Connectivity** - `ConnectedComponents` (weak connectivity), `StronglyConnectedComponents`
- **Pathfinding** - `AStar<TVertex>`, `Dijkstra<TVertex>`, `ShortestPathResult<TVertex, TDistance>`

## Graph semantics

Adding an edge inserts missing endpoints. Exact duplicate edges are ignored. In an undirected graph, an edge and its reverse are the same logical edge; `Edges` contains it once, while `GetOutgoingEdges(vertex)` orients every incident edge from that vertex to its neighbor (including self-loops exactly once). Weighted edges with different weights between the same endpoints are distinct parallel edges. Removing one retains adjacency while another remains; removing a vertex removes all incident edges. Weighted representations require finite numeric weights but permit negatives for algorithms other than A* and Dijkstra.

A* and Dijkstra accept graphs with double weights. Examined edges must have finite nonnegative weights. A* needs a finite nonnegative admissible heuristic, which must be zero at the goal. The algorithms stop when the goal is reached, so they don't validate unexplored portions of a graph. An unreachable result has infinite distance and empty path. The pathfinding API can also be used with implicit graph implementations.

BFS and DFS return each visited vertex once; the root has no entry in the parent dictionary. Traversal order among equally eligible neighbors is not guaranteed. Topological sorting is for directed dependency graphs; cycles produce `IsAcyclic == false`. ConnectedComponents ignores direction; StronglyConnectedComponents requires mutual reachability.

## Order dependent tasks

```csharp
using MathForge.Graphs.Representations;
using MathForge.Graphs.Traversal;

var graph = new DirectedGraph<string>();
graph.AddEdge("build", "test");
graph.AddEdge("test", "package");
var result = TopologicalSort.Sort(graph);
if (result.IsAcyclic)
    Console.WriteLine(string.Join(" -> ", result.Order));
```

## Shortest route

```csharp
using MathForge.Graphs.Pathfinding;
using MathForge.Graphs.Representations;

var graph = new WeightedUndirectedGraph<string, double>();
graph.AddEdge("A", "B", 2);
graph.AddEdge("B", "C", 3);
graph.AddEdge("A", "C", 8);
var result = new Dijkstra<string>(graph).FindPath("A", "C");
// Distance: 5; Path: A, B, C.
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).