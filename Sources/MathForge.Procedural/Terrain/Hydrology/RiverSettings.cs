using MathForge.Numerics.Exceptions;

namespace MathForge.Terrain.Hydrology;

/// <summary>Controls how river channels are generated.</summary>
/// <param name="FlowThreshold">Accumulated flow required for channel formation.</param>
/// <param name="Depth">Depth of the carved channel.</param>
/// <param name="Smoothness">Controls the transition from the channel to its banks.</param>
public readonly record struct RiverSettings(
	float FlowThreshold,
	float Depth,
	float Smoothness)
{
	/// <summary>Checks the configuration before evaluation and throws for an invalid setting.</summary>
	public void Validate()
	{
        MathGuard.ThrowIfNotInRange(FlowThreshold, 0.001f, 1f, MathGuardExceptionKind.OutOfRangeDefault, nameof(FlowThreshold), null);

        ValidateUnit(Depth, nameof(Depth));
		ValidateUnit(Smoothness, nameof(Smoothness));
	}

	private static void ValidateUnit(float value, string name)
	{
		MathGuard.ThrowIfNotProbability(value, name);
	}
}