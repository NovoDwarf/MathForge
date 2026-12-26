namespace MathForge.Graphs.Results;

/// <summary>Groups vertices into maximal mutually reachable sets.</summary>
/// <typeparam name="T">Type identifying a vertex.</typeparam>
public sealed class StronglyConnectedComponentsResult<T>
{
	/// <summary>Gets the groups of vertices discovered by the traversal.</summary>
	public IReadOnlyList<IReadOnlySet<T>> Components { get; }

	/// <summary>Gets the number of components.</summary>
	public int Count => Components.Count;

	/// <summary>Stores the mutually reachable vertex sets.</summary>
	public StronglyConnectedComponentsResult(IReadOnlyList<IReadOnlySet<T>> components)
	{
		Components = components;
	}
}