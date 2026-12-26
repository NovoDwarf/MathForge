using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Numerics.Summation;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Uniform;

/// <summary>Generates random samples from the sum of independent standard uniform variables.</summary>
internal static class IrwinHallSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, int n) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(random);

		var sum = new CompensatedSum<T>();
		
		for (var i = 0; i < n; i++)
			sum.Add(random.NextFloatingPoint<T>());

		return sum.Value;
	}
}
