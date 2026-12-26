using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

public sealed partial class ZipfMandelbrotFunctions<TReal>
	where TReal : IFloatingPointIeee754<TReal>
{
	#region Probability Functions

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public TReal LogProbabilityMass(int k)
	{
		if (k < 1 || k > N)
			return TReal.NegativeInfinity;

		return LogWeight(k) - _logScaledNormalization;
	}

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public TReal ProbabilityMass(int k)
		=> TReal.Exp(LogProbabilityMass(k));

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public TReal LogCumulativeDistribution(int k)
	{
		if (k < 1)
			return TReal.NegativeInfinity;

		if (k >= N)
			return TReal.Zero;

		var logCdf = _logPrefix[k] - _logScaledNormalization;

		if (NumericUtils.LessThanOrEqual(logCdf, -Logs<TReal>.NaturalTwo))
			return logCdf;

		return LogMath.LogOneMinusExp(LogSurvivalFunction(k));
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public TReal CumulativeDistribution(int k) 
		=> TReal.Exp(LogCumulativeDistribution(k));

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public int Quantile(TReal p)
	{
		MathGuard.ThrowIfNotProbability(p);

		if (NumericUtils.AreEqual(p, TReal.Zero) || N == 1)
			return 1;

		if (NumericUtils.AreEqual(p, TReal.One))
			return N;

		var upperTail = NumericUtils.GreaterThan(p, Fractions<TReal>.Half);
		var target = upperTail ? TReal.LogP1(-p) : TReal.Log(p);

		var low = 1;
		var high = N;

		while (low < high)
		{
			var middle = low + (high - low) / 2;
			var reached = upperTail ? NumericUtils.LessThanOrEqual(LogSurvivalFunction(middle), target) : NumericUtils.GreaterThanOrEqual(LogCumulativeDistribution(middle), target);

			if (reached)
				high = middle;
			else
				low = middle + 1;
		}

		return low;
	}

	#region Reliability

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(int k)
	{
		if (k < 1)
			return TReal.Zero;

		if (k >= N)
			return TReal.NegativeInfinity;

		return TReal.Min(TReal.Zero, _logSuffix[k + 1] - _logScaledNormalization);
	}

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(int k)
		=> TReal.Exp(LogSurvivalFunction(k));

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(int k)
	{
		if (k < 1 || k > N)
			return TReal.NaN;

		if (k == N)
			return TReal.One;

		var logHazard = LogWeight(k) - _logSuffix[k];

		if (TReal.IsNaN(logHazard))
		{
			// Extreme exponents can make both
			// logarithms equal to negative infinity.
			return CalculateRelativeHazard(k);
		}

		return TReal.Exp(TReal.Min(TReal.Zero, logHazard));
	}

	private TReal CalculateRelativeHazard(int k)
	{
		var sum = new CompensatedSum<TReal>();
		var anchor = _shift + (TReal.CreateChecked(k) - TReal.One);

		sum.Add(TReal.One);

		for (var j = k + 1; j <= N; j++)
		{
			var logWeight = -S * TReal.LogP1((TReal.CreateChecked(j) - TReal.CreateChecked(k)) / anchor);
			sum.Add(TReal.Exp(logWeight));
		}

		return TReal.One / sum.Value;
	}

	#endregion
}
