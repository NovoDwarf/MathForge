namespace MathForge.Core;

/// <summary>
/// Represents a mathematical entity.
/// </summary>
public abstract class MathEntity
{
	/// <summary>Gets the identifier created for this entity instance.</summary>
	public Guid Id { get; } = Guid.NewGuid();

	/// <summary>Gets the display name supplied by the entity.</summary>
	public virtual string Name => "Name";

	/// <summary>Gets the description supplied by the entity.</summary>
	public virtual string Description => "Desc";

	/// <summary>Applies parameter values in declaration order. The base implementation leaves the entity unchanged.</summary>
	public virtual void Set(params object[] parameters) { }
}
