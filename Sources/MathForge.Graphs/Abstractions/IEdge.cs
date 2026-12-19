namespace MathForge.Graphs.Abstractions;

public interface IEdge<TVertex>
{
	TVertex Source { get; }

	TVertex Target { get; }
}