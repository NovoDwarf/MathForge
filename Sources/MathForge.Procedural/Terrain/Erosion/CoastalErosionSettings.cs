using MathForge.Numerics.Exceptions;

namespace MathForge.Terrain.Erosion;

/// <summary>Configures coastal erosion.</summary>
/// <param name="WaterLevel">Reference elevation of the water surface.</param>
/// <param name="BeachSize">Width parameter for the shoreline transition.</param>
/// <param name="InlandInfluence">Extent of the effect above water level.</param>
/// <param name="UnderwaterSmoothing">Amount of smoothing below water level.</param>
public readonly record struct CoastalErosionSettings(
	float WaterLevel,
	float BeachSize,
	float InlandInfluence,
	int UnderwaterSmoothing)
{
	/// <summary>Checks the configuration before evaluation and throws for an invalid setting.</summary>
	public void Validate()
	{
        MathGuard.ThrowIfNotProbability(WaterLevel);
        MathGuard.ThrowIfNotProbability(BeachSize);
        MathGuard.ThrowIfNotProbability(InlandInfluence);
        MathGuard.ThrowIfNegative(UnderwaterSmoothing);
	}
}