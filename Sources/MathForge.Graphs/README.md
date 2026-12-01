# MathForge.Graphs

## Overview

Graph structures and algorithms.

## Features

- Directed and undirected graphs with edge types.
- Topological sorting and A* path search.

## Usage

```csharp
using MathForge.Graphs;
using MathForge.Graphs.Entities;

var graph = new DirectedGraph<string>();
graph.AddEdge("build", "test");
var result = TopologicalSort.Sort<string, Edge<string>>(graph);
var order = result.Order;
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
