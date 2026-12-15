using System.Numerics;
using MathForge.Noises.Abstractions.Options;

namespace MathForge.Noises.Gradient.OpenSimplex;

public sealed record OpenSimplexOptions<T> : SeedNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	public OpenSimplexNoise2DType Type2D { get; init; } = OpenSimplexNoise2DType.Default;

	public OpenSimplexNoise3DType Type3D { get; init; } = OpenSimplexNoise3DType.Unrotated;

	public OpenSimplexNoise4DType Type4D { get; init; } = OpenSimplexNoise4DType.Unskewed;
}