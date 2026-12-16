using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

/// <summary>Evaluates probability functions for the leading nonzero digit in a given radix under Benford’s law.</summary>
public static partial class BenfordFunctions<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Calculates the shannon entropy.</summary>
	[Pure]
	public static TReal ShannonEntropy(int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (radix == 2)
			return TReal.Zero;

		var logRadix = TReal.Log(TReal.CreateChecked(radix));
		var logLogRadix = TReal.Log(logRadix);

		var sum = new CompensatedSum<TReal>();

		for (var k = 1; k < radix; k++)
		{
			var numerator = TReal.LogP1(TReal.One / TReal.CreateChecked(k));
			var probability = numerator / logRadix;
			var logProbability = TReal.Log(numerator) - logLogRadix;

			sum.Add(-probability * logProbability);
		}

		return sum.Value;
	}

	private static (TReal Sign, TReal LogMagnitude) EvaluateLogSignedDifference(TReal positive, TReal negative)
	{
		var difference = new SignedLog<TReal>(TReal.One, positive) - new SignedLog<TReal>(TReal.One, negative);
		return (difference.Sign, difference.LogMagnitude);
	}
}
