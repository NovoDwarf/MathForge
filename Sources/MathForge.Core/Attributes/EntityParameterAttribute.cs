namespace MathForge.Core.Attributes;

/// <summary>Associates an entity parameter with its display and description keys.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class EntityParameterAttribute : Attribute
{
	/// <summary>Builds the parameter resource keys from its name.</summary>
	public EntityParameterAttribute(string name)
	{
		NameKey = $"Param_{name}_Name";
		DescKey = $"Param_{name}_Desc";
	}

	/// <summary>Gets the resource key for the parameter name.</summary>
	public string NameKey { get; }
	/// <summary>Gets the resource key for the parameter description.</summary>
	public string DescKey { get; }
}