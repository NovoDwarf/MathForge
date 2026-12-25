using MathForge.Graphs.Abstractions;

namespace MathForge.Graphs.Representations;

public abstract class Graph<TVertex, TEdge> : IMutableGraph<TVertex, TEdge>
    where TVertex : notnull
    where TEdge : IEdge<TVertex>
{
    protected readonly HashSet<TVertex> VertexSet = [];
    protected readonly HashSet<TEdge> EdgeSet = [];
    protected readonly Dictionary<TVertex, HashSet<TVertex>> Adjacency = [];
    protected readonly Dictionary<TVertex, HashSet<TEdge>> OutgoingEdges = [];

    public IEnumerable<TVertex> Vertices => VertexSet.Select(static vertex => vertex);
    public IEnumerable<TEdge> Edges => EdgeSet.Select(static edge => edge);
    public int VertexCount => VertexSet.Count;
    public int EdgeCount => EdgeSet.Count;

    public abstract void AddEdge(TEdge edge);

    public virtual void AddVertex(TVertex vertex)
    {
        if (!VertexSet.Add(vertex))
            return;

        Adjacency.Add(vertex, []);
        OutgoingEdges.Add(vertex, []);
    }

    public virtual IEnumerable<TVertex> GetNeighbors(TVertex vertex)
        => Adjacency.TryGetValue(vertex, out var neighbors)
            ? neighbors.Select(static neighbor => neighbor) : [];

    public virtual IEnumerable<TEdge> GetOutgoingEdges(TVertex vertex)
        => OutgoingEdges.TryGetValue(vertex, out var edges)
            ? edges.Select(static edge => edge) : [];

    // Undirected graphs supply the opposite orientation of an edge.
    protected virtual bool TryReverseEdge(TEdge edge, out TEdge reverse)
    {
        reverse = default!;
        return false;
    }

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

    public bool ContainsVertex(TVertex vertex) => VertexSet.Contains(vertex);

    public bool ContainsEdge(TEdge edge) => EdgeSet.Contains(edge)
        || TryReverseEdge(edge, out var reverse) && EdgeSet.Contains(reverse);
}