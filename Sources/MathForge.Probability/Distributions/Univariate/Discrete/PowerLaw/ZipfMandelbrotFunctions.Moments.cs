using MathForge.Numerics.Exceptions;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

public sealed partial class ZipfMandelbrotFunctions
{
	private UnivariateMoments<double> CalculateMoments()
	{
		if (N == 1)
			return new UnivariateMoments<double>(1.0, 0.0, double.NaN, double.NaN);
		
		// Calculate moments of Y = X - 1.
		var first = new CompensatedSum<double>();

		for (var k = 2; k <= N; k++)
		{
			var term = Math.Exp(Math.Log(k - 1.0) + LogProbabilityMass(k));

			first.Add(term);
		}

		var mean = first.Value;

		var second = new CompensatedSum<double>();
		var third = new CompensatedSum<double>();
		var fourth = new CompensatedSum<double>();

		for (var k = 1; k <= N; k++)
		{
			var delta = k - 1.0 - mean;

			if (delta == 0.0)
				continue;

			var logP = LogProbabilityMass(k);
			var logDelta = Math.Log(Math.Abs(delta));

			second.Add(Math.Exp(logP + 2.0 * logDelta));
			third.Add(Math.CopySign(Math.Exp(logP + 3.0 * logDelta), delta));
			fourth.Add(Math.Exp(logP + 4.0 * logDelta));
		}

		var variance = second.Value;

		if (variance == 0.0)
		{
			return new UnivariateMoments<double>(
				1.0 + mean,
				0.0,
				double.NaN,
				double.NaN);
		}

		return new UnivariateMoments<double>(
			1.0 + mean,
			variance,
			third.Value / variance / Math.Sqrt(variance),
			fourth.Value / variance / variance - 3.0);
	}

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public double RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0 || N == 1)
			return 1.0;

		var logSum = double.NegativeInfinity;

		for (var k = 1; k <= N; k++)
		{
			var term = order * Math.Log(k) + LogProbabilityMass(k);

			logSum = LogMath.LogAddExp(logSum, term);
		}

		return Math.Exp(logSum);
	}

	#region Generating Functions

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public double ProbabilityGeneratingFunction(double z)
	{
		MathArgumentException.ThrowIfNotProbability(z);

		if (z == 0.0)
			return 0.0;

		if (z == 1.0)
			return 1.0;

		return MomentGeneratingFunction(Math.Log(z));
	}

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public double MomentGeneratingFunction(double t)
	{
		return Math.Exp(LogMomentGeneratingFunction(t));
	}

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public double LogMomentGeneratingFunction(double t)
	{
		if (double.IsNaN(t))
			return double.NaN;

		if (t == 0.0)
			return 0.0;

		if (double.IsInfinity(t) || N == 1)
			return t;

		// Anchor at the endpoint with the largest
		// exponential multiplier.
		var anchor = t > 0.0 ? N : 1;
		var logSum = double.NegativeInfinity;

		for (var k = 1; k <= N; k++)
		{
			var term = t * (k - (double)anchor) + LogProbabilityMass(k);

			logSum = LogMath.LogAddExp(logSum, term);
		}

		return t * anchor + logSum;
	}

	#endregion

	private double CalculateEntropy()
	{
		if (N == 1)
			return 0.0;

		var sum = new CompensatedSum<double>();

		for (var k = 1; k <= N; k++)
		{
			var logP = LogProbabilityMass(k);

			if (double.IsNegativeInfinity(logP))
				continue;

			var p = Math.Exp(logP);

			sum.Add(-p * logP);
		}

		return sum.Value;
	}
}
