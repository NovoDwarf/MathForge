# Graph semantics

MathForge.Graphs represents finite networks of vertices and edges, including directed and undirected variants. Weighted graphs attach a numeric value to each edge.

## Edge identity and graph mutation

Adding an edge inserts missing endpoints. An exact duplicate edge is ignored. For an undirected representation, an edge and its reverse are one logical edge: the edge collection contains it once and outgoing queries orient it from the queried vertex. A self-loop is returned once.

Weighted edges with the same endpoints but different weights are parallel edges. Removing one does not remove adjacency if another connecting edge remains. Removing a vertex removes its incident edges.

Weighted representations require finite weights but can represent negative edges. The supported shortest-path algorithms impose stricter conditions.

## Select an algorithm

| Operation | Algorithm and contract |
| --- | --- |
| Reachability / minimum edge count | Breadth-first traversal. |
| Explore reachable vertices | Depth-first traversal. |
| Weak connectivity | Connected components, ignoring edge direction. |
| Mutual reachability | Strongly connected components. |
| Dependency ordering | Topological sort; cycles prevent a valid ordering. |
| Minimum total edge weight | Dijkstra for finite nonnegative double weights. |
| Goal-directed shortest path | A* with finite nonnegative edge weights and an admissible heuristic. |

Traversal order among equally eligible vertices is unspecified. Do not depend on tie ordering or choose a route merely because it appears first.

## Shortest-path results

The search algorithms validate explored weights, not the entire graph. A* requires a nonnegative, finite admissible heuristic that is zero at the goal. The heuristic should not overestimate remaining cost.

Check the result's `Found` property. For an unreachable goal, the returned distance is positive infinity and the path is empty. Negative-weight routes are not supported by Dijkstra or A*.

See [find a shortest path](../guides/ShortestPath.md) and [MathForge.Graphs](../modules/MathForge.Graphs/README.md).
