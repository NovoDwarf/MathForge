# MathForge.Graphs

## Overview

MathForge.Graphs focuses on graph theory and the algorithms used to study networks. Graphs describe systems through their elements and the relationships between them. Direction, weights and other properties give those relationships meaning in a particular model.

The module’s scope includes how to represent a network, explore its structure and solve problems involving connectivity, dependencies, routes and costs.

## API

- **Graph representations** — `DirectedGraph<TVertex>`, `UndirectedGraph<TVertex>`
- **Edges** — `Edge<TVertex>`, `WeightedEdge<TVertex, TWeight>`
- **Traversal and ordering** — `TopologicalSort`, `TopologicalSortResult<TVertex>`
- **Pathfinding** — `AStar<TVertex>`, `ShortestPathResult<TVertex, TDistance>`

## Order dependent tasks

```csharp
using MathForge.Graphs.Edges;
using MathForge.Graphs.Representations;
using MathForge.Graphs.Traversal;

var graph = new DirectedGraph<string>();
graph.AddEdge("build", "test");
graph.AddEdge("test", "package");
var result = TopologicalSort.Sort<string, Edge<string>>(graph);

if (result.IsAcyclic)
    System.Console.WriteLine(string.Join(" -> ", result.Order));
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
