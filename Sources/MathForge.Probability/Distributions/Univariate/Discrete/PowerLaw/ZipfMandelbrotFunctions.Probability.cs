using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

public sealed partial class ZipfMandelbrotFunctions
{
	#region Probability Functions

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public double LogProbabilityMass(int k)
	{
		if (k < 1 || k > N)
			return double.NegativeInfinity;

		return LogWeight(k) - _logScaledNormalization;
	}

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public double ProbabilityMass(int k)
		=> Math.Exp(LogProbabilityMass(k));

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public double LogCumulativeDistribution(int k)
	{
		if (k < 1)
			return double.NegativeInfinity;

		if (k >= N)
			return 0.0;

		var logCdf = _logPrefix[k] - _logScaledNormalization;

		if (logCdf <= -Math.Log(2.0))
			return logCdf;

		return LogMath.LogOneMinusExp(LogSurvivalFunction(k));
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public double CumulativeDistribution(int k)
	{
		return Math.Exp(LogCumulativeDistribution(k));
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public int Quantile(double p)
	{
		MathArgumentException.ThrowIfNotProbability(p);

		if (p == 0.0 || N == 1)
			return 1;

		if (p == 1.0)
			return N;

		var upperTail = p > 0.5;
		var target = upperTail ? double.LogP1(-p) : Math.Log(p);

		var low = 1;
		var high = N;

		while (low < high)
		{
			var middle = low + (high - low) / 2;
			var reached = upperTail ? LogSurvivalFunction(middle) <= target : LogCumulativeDistribution(middle) >= target;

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
	public double LogSurvivalFunction(int k)
	{
		if (k < 1)
			return 0.0;

		if (k >= N)
			return double.NegativeInfinity;

		return Math.Min(0.0, _logSuffix[k + 1] - _logScaledNormalization);
	}

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public double SurvivalFunction(int k)
	{
		return Math.Exp(LogSurvivalFunction(k));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public double HazardFunction(int k)
	{
		if (k < 1 || k > N)
			return double.NaN;

		if (k == N)
			return 1.0;

		var logHazard = LogWeight(k) - _logSuffix[k];

		if (double.IsNaN(logHazard))
		{
			// Extreme exponents can make both
			// logarithms equal to negative infinity.
			return CalculateRelativeHazard(k);
		}

		return Math.Exp(
			Math.Min(0.0, logHazard));
	}

	private double CalculateRelativeHazard(int k)
	{
		var sum = new CompensatedSum<double>();
		var anchor = _shift + (k - 1.0);

		sum.Add(1.0);

		for (var j = k + 1; j <= N; j++)
		{
			var logWeight = -S * double.LogP1((j - (double)k) / anchor);

			sum.Add(Math.Exp(logWeight));
		}

		return 1.0 / sum.Value;
	}

	#endregion
}
