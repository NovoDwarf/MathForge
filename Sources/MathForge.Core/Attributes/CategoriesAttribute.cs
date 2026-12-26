namespace MathForge.Core.Attributes;

/// <summary>Assigns an ordered category path to a mathematical entity.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class CategoriesAttribute : Attribute
{
	/// <summary>Gets the category names from the root to the leaf.</summary>
	public IReadOnlyList<string> Path { get; }

	/// <summary>Stores the ordered segments of the category path.</summary>
	public CategoriesAttribute(params string[] paths)
	{
		Path = [.. paths.Where(p => !string.IsNullOrEmpty(p)).Select(p => $"Category_{p}_Name")];
	}
}