namespace MathForge.Fields;

/// <summary>Specifies how sampling handles coordinates outside a rectangular field.</summary>
public enum FieldBoundaryMode
{
	/// <summary>Rejects coordinates outside the field.</summary>
	Throw = 0,
	/// <summary>Projects each coordinate onto the valid index range.</summary>
	Clamp,
	/// <summary>Repeats the field periodically along each axis.</summary>
	Wrap,
	/// <summary>Reverses direction at each edge without duplicating the edge cell.</summary>
	Mirror,
	/// <summary>Reverses direction at each edge and repeats the edge cell.</summary>
	Reflect,
	/// <summary>Samples the specified fallback value outside the field.</summary>
	Constant
}