namespace MathForge.Noise.Gradient.OpenSimplex;

/// <summary>Selects the coordinate orientation for 2D OpenSimplex noise.</summary>
public enum OpenSimplexNoise2DType
{
	/// <summary>Gets the shared default implementation.</summary>
	Default,
	/// <summary>Uses lattice coordinates after the unskewing transform.</summary>
	Unskewed,
	/// <summary>Orients the lattice to reduce artifacts along X.</summary>
	ImproveX
}