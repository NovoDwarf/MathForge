using MathForge.Graphs.Abstractions;

namespace MathForge.Graphs.Representations;

/// <summary>Stores vertices, edges and adjacency indices shared by graph implementations.</summary>
/// <typeparam name="TVertex">Vertex identifier used by the graph.</typeparam>
/// <typeparam name="TEdge">Edge representation containing the endpoints.</typeparam>
public abstract class Graph<TVertex, TEdge> : IMutableGraph<TVertex, TEdge>
    where TVertex : notnull
    where TEdge : IEdge<TVertex>
{
    /// <summary>Stores the distinct vertices used by the adjacency indices.</summary>
    protected readonly HashSet<TVertex> VertexSet = [];
    /// <summary>Stores registered edges for membership tests.</summary>
    protected readonly HashSet<TEdge> EdgeSet = [];
    /// <summary>Maps vertices to their directly reachable neighbors.</summary>
    protected readonly Dictionary<TVertex, HashSet<TVertex>> Adjacency = [];
    /// <summary>Maps vertices to edges that can be traversed from them.</summary>
    protected readonly Dictionary<TVertex, HashSet<TEdge>> OutgoingEdges = [];

    /// <summary>Enumerates the vertices in the graph.</summary>
    public IEnumerable<TVertex> Vertices => VertexSet.Select(static vertex => vertex);
    /// <summary>Enumerates the stored edges.</summary>
    public IEnumerable<TEdge> Edges => EdgeSet.Select(static edge => edge);
    /// <summary>Gets the number of registered vertices, including isolated vertices.</summary>
    public int VertexCount => VertexSet.Count;
    /// <summary>Gets the number of stored edges.</summary>
    public int EdgeCount => EdgeSet.Count;

    /// <summary>Adds a connection between the supplied endpoints.</summary>
    /// <param name="edge">Connection to add, remove or inspect.</param>
    public abstract void AddEdge(TEdge edge);

    /// <summary>Registers a vertex, leaving an existing vertex unchanged.</summary>
    /// <param name="vertex">Vertex whose membership or adjacency is queried.</param>
    public virtual void AddVertex(TVertex vertex)
    {
        if (!VertexSet.Add(vertex))
            return;

        Adjacency.Add(vertex, []);
        OutgoingEdges.Add(vertex, []);
    }

    /// <summary>Enumerates neighboring coordinates by applying offsets to the supplied position.</summary>
    /// <param name="vertex">Vertex whose membership or adjacency is queried.</param>
    public virtual IEnumerable<TVertex> GetNeighbors(TVertex vertex)
        => Adjacency.TryGetValue(vertex, out var neighbors)
            ? neighbors.Select(static neighbor => neighbor) : [];

    /// <summary>Enumerates edges leaving the given vertex.</summary>
    /// <param name="vertex">Vertex whose membership or adjacency is queried.</param>
    public virtual IEnumerable<TEdge> GetOutgoingEdges(TVertex vertex)
        => OutgoingEdges.TryGetValue(vertex, out var edges)
            ? edges.Select(static edge => edge) : [];

    // Undirected graphs supply the opposite orientation of an edge.
    /// <summary>Attempts to construct the opposite orientation of an undirected connection.</summary>
    protected virtual bool TryReverseEdge(TEdge edge, out TEdge reverse)
    {
        reverse = default!;
        return false;
    }

    /// <summary>Registers the endpoints and updates the edge and adjacency indices.</summary>
    /// <param name="edge">Connection to add, remove or inspect.</param>
    protected void AddEdgeCore(TEdge edge)
    {
        AddVertex(edge.Source);
        AddVertex(edge.Target);
        var reversible = TryReverseEdge(edge, out var reverse);
        if (reversible && EdgeSet.Contains(reverse))
            return;
        if (!EdgeSet.Add(edge))
            return;

        AddOutgoing(edge);
        if (reversible)
            AddOutgoing(reverse);
    }

    /// <summary>Removes the vertex and its incident edges.</summary>
    /// <param name="vertex">Vertex whose membership or adjacency is queried.</param>
    public virtual bool RemoveVertex(TVertex vertex)
    {
        if (!VertexSet.Contains(vertex))
            return false;

        var comparer = EqualityComparer<TVertex>.Default;
        var incident = EdgeSet.Where(edge => comparer.Equals(edge.Source, vertex)
            || comparer.Equals(edge.Target, vertex)).ToArray();

        foreach (var edge in incident)
            RemoveEdge(edge);

        VertexSet.Remove(vertex);
        Adjacency.Remove(vertex);
        OutgoingEdges.Remove(vertex);
        return true;
    }

    /// <summary>Removes the specified connection from the graph.</summary>
    /// <param name="edge">Connection to add, remove or inspect.</param>
    public virtual bool RemoveEdge(TEdge edge)
    {
        var reversible = TryReverseEdge(edge, out var reverse);
        if (!EdgeSet.Remove(edge))
        {
            if (!reversible || !EdgeSet.Remove(reverse))
                return false;
        }

        RemoveOutgoing(edge);
        if (reversible)
            RemoveOutgoing(reverse);
        return true;
    }

    private void AddOutgoing(TEdge edge)
    {
        Adjacency[edge.Source].Add(edge.Target);
        OutgoingEdges[edge.Source].Add(edge);
    }

    private void RemoveOutgoing(TEdge edge)
    {
        var edges = OutgoingEdges[edge.Source];
        edges.Remove(edge);
        if (!edges.Any(candidate => EqualityComparer<TVertex>.Default.Equals(candidate.Target, edge.Target)))
            Adjacency[edge.Source].Remove(edge.Target);
    }

    /// <summary>Tests whether the vertex is registered.</summary>
    /// <param name="vertex">Vertex whose membership or adjacency is queried.</param>
    public bool ContainsVertex(TVertex vertex) => VertexSet.Contains(vertex);

    /// <summary>Tests whether the graph contains the specified edge.</summary>
    /// <param name="edge">Connection to add, remove or inspect.</param>
    public bool ContainsEdge(TEdge edge) => EdgeSet.Contains(edge)
        || TryReverseEdge(edge, out var reverse) && EdgeSet.Contains(reverse);
}