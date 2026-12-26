namespace MathForge.Terrain.Erosion;

/// <summary>Holds the elevation, water depth and beach fields produced by shoreline erosion.</summary>
public enum CoastalErosionOutput
{
	/// <summary>Gets the resulting terrain elevation.</summary>
	Elevation,
	
	/// <summary>Gets the water column above the terrain.</summary>
	WaterDepth,
	
	/// <summary>Gets the beach influence at the shoreline.</summary>
	Beach
}