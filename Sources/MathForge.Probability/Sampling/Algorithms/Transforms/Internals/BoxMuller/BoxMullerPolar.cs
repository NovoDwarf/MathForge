using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Sampling.Algorithms.Transforms.Internals.BoxMuller;

public static class BoxMullerPolar
{
	public static Float2 Transform(IRandom random)
	{
		double x, y, s;
		do
		{
			x = 2.0 * random.NextDouble() - 1.0;
			y = 2.0 * random.NextDouble() - 1.0;
			s = x * x + y * y;
		} while (NumericUtils.GreaterThanOrEqual(s, 1d) || NumericUtils.ApproximatelyZero(s, 0d));

		var factor = Math.Sqrt(-2.0 * Math.Log(s) / s);

		return new Float2(x * factor, y * factor);
	}
}