using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

public sealed partial class ZipfMandelbrotFunctions<TReal>
	where TReal : IFloatingPointIeee754<TReal>
{
	private UnivariateMoments<TReal> CalculateMoments()
	{
		if (N == 1)
			return new UnivariateMoments<TReal>(TReal.One, TReal.Zero, TReal.NaN, TReal.NaN);

		// Calculate moments of Y = X - 1.
		var first = new CompensatedSum<TReal>();

		for (var k = 2; k <= N; k++)
		{
			var term = TReal.Exp(TReal.Log(TReal.CreateChecked(k) - TReal.One) + LogProbabilityMass(k));

			first.Add(term);
		}

		var mean = first.Value;

		var second = new CompensatedSum<TReal>();
		var third = new CompensatedSum<TReal>();
		var fourth = new CompensatedSum<TReal>();

		for (var k = 1; k <= N; k++)
		{
			var delta = TReal.CreateChecked(k) - TReal.One - mean;

			if (NumericUtils.AreEqual(delta, TReal.Zero))
				continue;

			var logP = LogProbabilityMass(k);
			var logDelta = TReal.Log(TReal.Abs(delta));

			second.Add(TReal.Exp(logP + Numbers<TReal>.Two * logDelta));
			third.Add(TReal.CopySign(TReal.Exp(logP + Numbers<TReal>.Three * logDelta), delta));
			fourth.Add(TReal.Exp(logP + Numbers<TReal>.Four * logDelta));
		}

		var variance = second.Value;

		if (NumericUtils.AreEqual(variance, TReal.Zero))
		{
			return new UnivariateMoments<TReal>(
				TReal.One + mean,
				TReal.Zero,
				TReal.NaN,
				TReal.NaN);
		}

		return new UnivariateMoments<TReal>(
			Mean: TReal.One + mean,
			Variance: variance,
			Skewness: third.Value / variance / TReal.Sqrt(variance),
			ExcessKurtosis: fourth.Value / variance / variance - Numbers<TReal>.Three);
	}

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public TReal RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0 || N == 1)
			return TReal.One;

		var logSum = TReal.NegativeInfinity;

		for (var k = 1; k <= N; k++)
		{
			var term = TReal.CreateChecked(order) * TReal.Log(TReal.CreateChecked(k)) + LogProbabilityMass(k);
			logSum = LogMath.LogAddExp(logSum, term);
		}

		return TReal.Exp(logSum);
	}

	#region Generating Functions

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
	{
		MathGuard.ThrowIfNotProbability(z);

		if (NumericUtils.AreEqual(z, TReal.Zero))
			return TReal.Zero;

		if (NumericUtils.AreEqual(z, TReal.One))
			return TReal.One;

		return MomentGeneratingFunction(TReal.Log(z));
	}

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public TReal MomentGeneratingFunction(TReal t) 
		=> TReal.Exp(LogMomentGeneratingFunction(t));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public TReal LogMomentGeneratingFunction(TReal t)
	{
		if (TReal.IsNaN(t))
			return TReal.NaN;

		if (NumericUtils.AreEqual(t, TReal.Zero))
			return TReal.Zero;

		if (TReal.IsInfinity(t) || N == 1)
			return t;

		// Anchor at the endpoint with the largest
		// exponential multiplier.
		var anchor = NumericUtils.GreaterThan(t, TReal.Zero) ? N : 1;
		var logSum = TReal.NegativeInfinity;

		for (var k = 1; k <= N; k++)
		{
			var term = t * (TReal.CreateChecked(k) - TReal.CreateChecked(anchor)) + LogProbabilityMass(k);

			logSum = LogMath.LogAddExp(logSum, term);
		}

		return t * TReal.CreateChecked(anchor) + logSum;
	}

	#endregion

	private TReal CalculateEntropy()
	{
		if (N == 1)
			return TReal.Zero;

		var sum = new CompensatedSum<TReal>();

		for (var k = 1; k <= N; k++)
		{
			var logP = LogProbabilityMass(k);

			if (TReal.IsNegativeInfinity(logP))
				continue;

			var p = TReal.Exp(logP);

			sum.Add(-p * logP);
		}

		return sum.Value;
	}
}
