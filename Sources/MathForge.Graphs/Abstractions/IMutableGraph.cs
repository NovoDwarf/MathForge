namespace MathForge.Graphs.Abstractions;

public interface IMutableGraph<TVertex, TEdge> : IGraph<TVertex, TEdge>
{
	public void AddVertex(TVertex vertex);

	public void AddEdge(TEdge edge);

	public bool RemoveVertex(TVertex vertex);

	public bool RemoveEdge(TEdge edge);
}