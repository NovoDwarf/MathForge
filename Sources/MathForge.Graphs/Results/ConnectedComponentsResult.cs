namespace MathForge.Graphs.Results;

/// <summary>Groups vertices into connected components.</summary>
/// <typeparam name="T">Type identifying a vertex.</typeparam>
public sealed class ConnectedComponentsResult<T>
{
	/// <summary>Gets the groups of vertices discovered by the traversal.</summary>
	public IReadOnlyList<IReadOnlySet<T>> Components { get; }

	/// <summary>Gets the number of components.</summary>
	public int Count => Components.Count;

	/// <summary>Stores the connected vertex sets.</summary>
	public ConnectedComponentsResult(IReadOnlyList<IReadOnlySet<T>> components)
	{
		Components = components;
	}
}