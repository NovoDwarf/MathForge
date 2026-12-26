using MathForge.Numerics.Exceptions;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Algorithms.Transforms.Internals.BoxMuller;

namespace MathForge.Sampling.Algorithms.Transforms;

/// <summary>Generates pairs of standard normal variates from a uniform stream.</summary>
public static class BoxMullerTransform
{
	/// <summary>Draws two standard normal variates and returns them as vector components.</summary>
	public static Float2 Transform(IRandom random, BoxMullerAlgorithm algorithm = BoxMullerAlgorithm.Auto)
	{
		MathGuard.ThrowIfNull(random);

		return algorithm switch
		{
			BoxMullerAlgorithm.Auto => BoxMullerPolar.Transform(random),
			BoxMullerAlgorithm.Direct => BoxMullerDirect.Transform(random),
			BoxMullerAlgorithm.Polar => BoxMullerPolar.Transform(random),

			_ => throw new ArgumentOutOfRangeException(nameof(algorithm))
		};
	}
}