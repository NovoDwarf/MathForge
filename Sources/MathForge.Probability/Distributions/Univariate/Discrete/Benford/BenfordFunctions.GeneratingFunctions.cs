using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

public static partial class BenfordFunctions
{
	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public static double MomentGeneratingFunction(int radix, double t) 
		=> Math.Exp(LogMomentGeneratingFunction(radix, t));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public static double LogMomentGeneratingFunction(int radix, double t)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (double.IsNaN(t))
			return double.NaN;

		if (t == 0.0)
			return 0.0;

		if (radix == 2 || double.IsInfinity(t))
			return t;

		var maximum = radix - 1;
		var logRadix = Math.Log(radix);

		// Close to zero, evaluate M(t) - 1 directly.

		if (Math.Abs(t) <= 0.125 / maximum)
		{
			var sum = new CompensatedSum<double>();

			for (var k = 1; k < radix; k++)
			{
				var probability = double.LogP1(1.0 / k) / logRadix;
				sum.Add(probability * double.ExpM1(t * k));
			}

			return double.LogP1(sum.Value);
		}

		// Extract the largest exponential factor:
		//
		// M(t) = exp(t * endpoint)
		//        * sum(p_k * exp(t * (k-endpoint))).

		var endpoint = t > 0.0 ? maximum : 1;

		var logLogRadix = Math.Log(logRadix);
		var logSum = double.NegativeInfinity;

		for (var k = 1; k < radix; k++)
		{
			var term = LogProbabilityMassCore(k, logLogRadix) + t * (k - (double)endpoint);

			logSum = LogMath.LogAddExp(logSum, term);
		}

		return t * endpoint + logSum;
	}

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public static double ProbabilityGeneratingFunction(int radix, double z)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (double.IsNaN(z))
			return double.NaN;

		if (radix == 2)
			return z;

		if (z == 0.0)
			return 0.0;

		if (z == 1.0)
			return 1.0;

		if (double.IsPositiveInfinity(z))
			return double.PositiveInfinity;

		var maximum = radix - 1;

		if (double.IsNegativeInfinity(z))
			return (maximum & 1) == 0 ? double.PositiveInfinity : double.NegativeInfinity;
		
		if (z > 0.0)
			return Math.Exp(LogProbabilityGeneratingFunction(radix, z));

		// For negative arguments, separate positive
		// and negative terms in logarithmic space.

		var logAbsolute = Math.Log(-z);
		var logLogRadix = Math.Log(Math.Log(radix));

		var endpoint = logAbsolute > 0.0
			? maximum
			: 1;

		var positive = double.NegativeInfinity;
		var negative = double.NegativeInfinity;

		for (var k = 1; k < radix; k++)
		{
			var term = LogProbabilityMassCore(k, logLogRadix) + (k - (double)endpoint) * logAbsolute;

			if ((k & 1) == 0)
				positive = LogMath.LogAddExp(positive, term);
			
			else
				negative = LogMath.LogAddExp(negative, term);
		}

		var (sign, logMagnitude) = EvaluateLogSignedDifference(positive, negative);

		if (sign == 0.0)
			return 0.0;

		return sign * Math.Exp(logMagnitude + endpoint * logAbsolute);
	}

	/// <summary>Calculates the natural logarithm of the probability generating function.</summary>
	[Pure]
	public static double LogProbabilityGeneratingFunction(int radix, double z)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (double.IsNaN(z))
			return double.NaN;

		if (z == 0.0)
			return double.NegativeInfinity;

		if (z == 1.0)
			return 0.0;

		if (z < 0.0)
			return Math.Log(ProbabilityGeneratingFunction(radix, z));
		
		var logarithm = z >= 0.5 && z <= 1.5
			? double.LogP1(z - 1.0)
			: Math.Log(z);

		return LogMomentGeneratingFunction(radix, logarithm);
	}
}
