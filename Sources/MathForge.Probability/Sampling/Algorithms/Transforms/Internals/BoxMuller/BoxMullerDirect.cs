using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Sampling.Algorithms.Transforms.Internals.BoxMuller;

/// <summary>Uses a uniform angle and a logarithmic radius to generate two normal variates.</summary>
public static class BoxMullerDirect
{
	/// <summary>Draws two standard normal variates and returns them as vector components.</summary>
	/// <param name="random">Random stream from which to draw samples.</param>
	public static Float2 Transform(IRandom random)
	{
		double u1, u2;

		do
		{
			u1 = random.NextDouble();
			u2 = random.NextDouble();
		} while (NumericUtils.AreEqual(u1, 0.0) || NumericUtils.AreEqual(u2, 0.0));

		var x = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
		var y = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);

		return new Float2(x, y);
	}
}