using MathForge.Numerics.Exceptions;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Algorithms.Transforms.Internals.BoxMuller;

namespace MathForge.Sampling.Algorithms.Transforms;

public static class BoxMullerTransform
{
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