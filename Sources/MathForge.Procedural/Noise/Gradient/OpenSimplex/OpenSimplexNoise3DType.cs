namespace MathForge.Noise.Gradient.OpenSimplex;

/// <summary>Selects the coordinate orientation for 3D OpenSimplex noise.</summary>
public enum OpenSimplexNoise3DType
{
	/// <summary>Uses the input axes without an orientation rotation.</summary>
	Unrotated = 0,
	/// <summary>Orients the lattice to favor the XY plane.</summary>
	ImproveXY,
	/// <summary>Orients the lattice to favor the XZ plane.</summary>
	ImproveXZ,
	/// <summary>Uses the general-purpose fallback orientation.</summary>
	Fallback
}