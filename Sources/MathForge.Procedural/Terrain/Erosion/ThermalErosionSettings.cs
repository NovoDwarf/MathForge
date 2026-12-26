using MathForge.Numerics.Exceptions;

namespace MathForge.Terrain.Erosion;

/// <summary>Configures thermal erosion.</summary>
public sealed record ThermalErosionSettings
{
	/// <summary>Gets the number of simulation iterations.</summary>
	public int Iterations { get; init; } = 50;

	/// <summary>Gets the height difference above which material starts to move.</summary>
	public float Talus { get; init; } = 0.1f / 14f;

	/// <summary>Controls the amount of material redistributed per iteration.</summary>
	public float Strength { get; init; } = 0.5f;

	/// <summary>Checks the configuration before evaluation and throws for an invalid setting.</summary>
	public void Validate()
	{
		ArgumentOutOfRangeException.ThrowIfNegative(Iterations);

        MathGuard.ThrowIfNotNonNegativeFinite(Talus, MathGuardExceptionKind.OutOfRangeDefault, nameof(Talus), null);

        MathGuard.ThrowIfNotProbability(Strength, MathGuardExceptionKind.OutOfRangeDefault, nameof(Strength), null);
    }
}