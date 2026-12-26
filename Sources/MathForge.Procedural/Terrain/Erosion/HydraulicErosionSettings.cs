using MathForge.Numerics.Exceptions;

namespace MathForge.Terrain.Erosion;

/// <summary>Configures hydraulic erosion.</summary>
public sealed record HydraulicErosionSettings
{
	/// <summary>Gets the number of simulation iterations.</summary>
	public int Iterations { get; init; } = 50000;
	/// <summary>Limits how many steps a simulated droplet can travel.</summary>
	public int MaxLifetime { get; init; } = 40;
	/// <summary>Gets the radius of the erosion brush in grid cells.</summary>
	public int ErosionRadius { get; init; } = 3;

	/// <summary>Gets the contribution of the previous travel direction to the next step.</summary>
	public float Inertia { get; init; } = 0.05f;

	/// <summary>Scales the amount of sediment a droplet can carry.</summary>
	public float SedimentCapacityFactor { get; init; } = 4f;
	/// <summary>Sets the lower bound on droplet sediment capacity.</summary>
	public float MinSedimentCapacity { get; init; } = 0.01f;

	/// <summary>Controls the rate at which a droplet picks up material.</summary>
	public float ErodeSpeed { get; init; } = 0.3f;
	/// <summary>Controls the rate at which a droplet releases excess sediment.</summary>
	public float DepositSpeed { get; init; } = 0.3f;
	/// <summary>Controls the fraction of water lost per step.</summary>
	public float EvaporateSpeed { get; init; } = 0.01f;

	/// <summary>Controls how changes in elevation affect droplet speed.</summary>
	public float Gravity { get; init; } = 4f;

	/// <summary>Gets the water carried by a newly spawned droplet.</summary>
	public float InitialWater { get; init; } = 1f;
	/// <summary>Gets the speed assigned to a newly spawned droplet.</summary>
	public float InitialSpeed { get; init; } = 1f;

	/// <summary>Checks the configuration before evaluation and throws for an invalid setting.</summary>
	public void Validate()
	{
		ArgumentOutOfRangeException.ThrowIfNegative(Iterations);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaxLifetime);

        MathGuard.ThrowIfNotInRange(ErosionRadius, 1, 16, MathGuardExceptionKind.OutOfRangeDefault, nameof(ErosionRadius), null);

        ValidateUnit(Inertia, nameof(Inertia));
		ValidateUnit(ErodeSpeed, nameof(ErodeSpeed));
		ValidateUnit(DepositSpeed, nameof(DepositSpeed));
		ValidateUnit(EvaporateSpeed, nameof(EvaporateSpeed));

		ValidatePositive(SedimentCapacityFactor, nameof(SedimentCapacityFactor));
		ValidatePositive(MinSedimentCapacity, nameof(MinSedimentCapacity));
		ValidatePositive(Gravity, nameof(Gravity));
		ValidatePositive(InitialWater, nameof(InitialWater));
		ValidatePositive(InitialSpeed, nameof(InitialSpeed));
	}

	private static void ValidateUnit(float value, string name)
	{
		MathGuard.ThrowIfNotProbability(value, MathGuardExceptionKind.OutOfRangeDefault, name, null);
	}

	private static void ValidatePositive(float value, string name)
	{
		MathGuard.ThrowIfNotPositiveFinite(value, MathGuardExceptionKind.OutOfRangeDefault, name, null);
	}
}