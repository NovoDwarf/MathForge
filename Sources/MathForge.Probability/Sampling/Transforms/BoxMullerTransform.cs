using MathForge.LinearAlgebra.Vectors;
using MathForge.Random.Generators;
using MathForge.Sampling.Transforms.Internals.BoxMuller;



namespace MathForge.Sampling.Transforms;

public static class BoxMullerTransform
{
	public static Float2 Transform(IRandom random, BoxMullerAlgorithm algorithm = BoxMullerAlgorithm.Auto)
	{
		ArgumentNullException.ThrowIfNull(random);

		return algorithm switch
		{
			BoxMullerAlgorithm.Auto => BoxMullerPolar.Transform(random),
			BoxMullerAlgorithm.Direct => BoxMullerDirect.Transform(random),
			BoxMullerAlgorithm.Polar => BoxMullerPolar.Transform(random),

			_ => throw new ArgumentOutOfRangeException(nameof(algorithm))
		};
	}
}

public enum BoxMullerAlgorithm
{
	Auto,
	Direct,
	Polar
}