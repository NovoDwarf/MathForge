using System.Numerics;

namespace MathForge.Noise.Geometry;

/// <summary>Configures curl noise.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed record CurlNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the multiplier applied to input coordinates.</summary>
	public T Scale { get; init; } = T.One;

	/// <summary>Gets the multiplier applied to the signal magnitude.</summary>
	public T Amplitude { get; init; } = T.One;

	/// <summary>Gets the coordinate translation applied before sampling.</summary>
	public (T X, T Y, T Z) Offset { get; init; } = (T.Zero, T.Zero, T.Zero);

	/// <summary>Gets the coordinate step used for numerical differentiation.</summary>
	public T Epsilon { get; init; } = T.CreateChecked(0.01);
}