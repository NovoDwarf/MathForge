using System.Numerics;
using MathForge.Measurements.Dimensions;

namespace MathForge.Measurements.Units;

/// <summary>Defines a unit's dimension, quantity, system and conversion to canonical units.</summary>
/// <typeparam name="T">Numeric representation of the measured values.</typeparam>
public sealed class Unit<T> where T : INumber<T>
{
	/// <summary>Gets the identifier used to reference this definition in a catalog.</summary>
	public required string Id { get; init; }
	
	/// <summary>Gets the human-readable label of the definition.</summary>
	public required string DisplayName { get; init; }

	/// <summary>Gets the identifier of the quantity measured by this unit.</summary>
	public required string QuantityId { get; init; }
	
	/// <summary>Gets the identifier of the measurement system containing the unit.</summary>
	public required string SystemId { get; init; }

	/// <summary>Gets the base-dimension exponents describing this quantity.</summary>
	public Dimension? Dimension { get; init; }

	/// <summary>Indicates whether a scale prefix may be applied to this unit.</summary>
	public bool AllowPrefixes { get; init; }

	/// <summary>Gets the multiplier applied before any canonical offset.</summary>
	public T Factor { get; init; } = T.One;
	
	/// <summary>Returns the point translated by the supplied coordinate deltas.</summary>
	public T Offset { get; init; } = T.Zero;
}