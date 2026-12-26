namespace MathForge.Terrain.Erosion;

/// <summary>Describes the result of shoreline erosion at one location.</summary>
/// <param name="Elevation">Adjusted terrain elevation.</param>
/// <param name="WaterDepth">Depth of water over the resulting terrain.</param>
/// <param name="Beach">Beach influence at this location.</param>
public readonly record struct CoastalErosionSample(
	float Elevation,
	float WaterDepth,
	float Beach);