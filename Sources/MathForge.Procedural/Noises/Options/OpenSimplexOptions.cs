using System.Numerics;
using MathForge.LinearAlgebra.Vectors;

namespace MathForge.Noises.Options;

public sealed record OpenSimplexOptions<T> : SeedNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	public OpenSimplexOptions()
	{
		Seed = 0;
		Clamp01 = false;
	}

	public OpenSimplexNoise2DType Type2D { get; init; } = OpenSimplexNoise2DType.Default;

	public OpenSimplexNoise3DType Type3D { get; init; } = OpenSimplexNoise3DType.Unrotated;

	public OpenSimplexNoise4DType Type4D { get; init; } = OpenSimplexNoise4DType.Unskewed;
}