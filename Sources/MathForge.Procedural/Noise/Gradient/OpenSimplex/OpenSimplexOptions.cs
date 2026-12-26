using System.Numerics;
using MathForge.Noise.Abstractions.Options;

namespace MathForge.Noise.Gradient.OpenSimplex;

/// <summary>Controls sampling and seeding of OpenSimplex noise.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed record OpenSimplexOptions<T> : SeedNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Selects the 2D lattice orientation.</summary>
	public OpenSimplexNoise2DType Type2D { get; init; } = OpenSimplexNoise2DType.Default;

	/// <summary>Selects the 3D lattice orientation.</summary>
	public OpenSimplexNoise3DType Type3D { get; init; } = OpenSimplexNoise3DType.Unrotated;

	/// <summary>Selects the 4D lattice orientation.</summary>
	public OpenSimplexNoise4DType Type4D { get; init; } = OpenSimplexNoise4DType.Unskewed;
}