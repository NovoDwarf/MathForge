namespace MathForge.Noise.Gradient.OpenSimplex;

/// <summary>Selects the coordinate orientation for 4D OpenSimplex noise.</summary>
public enum OpenSimplexNoise4DType
{
	/// <summary>Uses lattice coordinates after the unskewing transform.</summary>
	Unskewed = 0,
	/// <summary>Favors the three spatial axes in a four-dimensional sample.</summary>
	ImproveXYZ,
	/// <summary>Favors spatial coordinates with emphasis on the XZ plane.</summary>
	ImproveXYZ_ImproveXZ,
	/// <summary>Favors spatial coordinates with emphasis on the XY plane.</summary>
	ImproveXYZ_ImproveXY,
	/// <summary>Uses the general-purpose fallback orientation.</summary>
	Fallback
}