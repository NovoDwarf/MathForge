namespace MathForge.Graphics.Filling.Seeds;

/// <summary>
/// Specifies the connectivity of a two-dimensional raster.
/// </summary>
public enum RasterConnectivity
{
	/// <summary>Connects orthogonally adjacent cells.</summary>
	Four = 4,

	/// <summary>Connects orthogonally and diagonally adjacent cells.</summary>
	Eight = 8
}