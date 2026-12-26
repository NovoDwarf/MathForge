namespace MathForge.Graphs.Paths;

/// <summary>Stores the ordered vertices of a path.</summary>
/// <typeparam name="T">Type identifying a vertex.</typeparam>
public sealed class GraphPath<T>
{
	/// <summary>Gets the sequence of vertices in traversal order.</summary>
	public IReadOnlyList<T> Vertices { get; }

	/// <summary>Stores vertices in path order.</summary>
	/// <param name="vertices">Vertices in path order.</param>
	public GraphPath(IReadOnlyList<T> vertices)
	{
		Vertices = vertices;
	}
}