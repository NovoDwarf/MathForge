using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

/// <summary>Evaluates probability functions for the leading nonzero digit in a given radix under Benford’s law.</summary>
public static partial class BenfordFunctions
{
	/// <summary>Calculates the shannon entropy.</summary>
	[Pure]
	public static double ShannonEntropy(int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (radix == 2)
			return 0.0;

		var logRadix = Math.Log(radix);
		var logLogRadix = Math.Log(logRadix);

		var sum = new CompensatedSum<double>();

		for (var k = 1; k < radix; k++)
		{
			var numerator = double.LogP1(1.0 / k);
			var probability = numerator / logRadix;
			var logProbability = Math.Log(numerator) - logLogRadix;

			sum.Add(-probability * logProbability);
		}

		return sum.Value;
	}

	private static (double Sign, double LogMagnitude) EvaluateLogSignedDifference(double positive, double negative)
	{
		var difference = new SignedLog<double>(1.0, positive) - new SignedLog<double>(1.0, negative);
		return (difference.Sign, difference.LogMagnitude);
	}
}
