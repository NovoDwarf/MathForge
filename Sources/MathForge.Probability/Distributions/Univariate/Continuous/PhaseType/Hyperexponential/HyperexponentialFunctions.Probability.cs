using System.Numerics;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType.Hyperexponential;

public sealed partial class HyperexponentialFunctions<T>
	where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	#region Probability Functions

	/// <summary>Calculates the probability density.</summary>
	[Pure]
	public T ProbabilityDensity(T x)
		=> T.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the logarithmic probability density.</summary>
	[Pure]
	public T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero) || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		if (IsExponential)
			return T.FusedMultiplyAdd(-MinimumRate, x, _logMinimumRate);

		var result = T.NegativeInfinity;

		for (var i = 0; i < ComponentCount; i++)
		{
			if (T.IsZero(_probabilities[i]))
				continue;

			var term = T.FusedMultiplyAdd(-_rates[i], x, _logProbabilities[i] + _logRates[i]);

			result = LogMath.LogAddExp(result, term);
		}

		return result;
	}

	/// <summary>Calculates the cumulative probability.</summary>
	[Pure]
	public T CumulativeDistribution(T x)
		=> T.Exp(LogCumulativeDistribution(x));

	/// <summary>Calculates the logarithmic cumulative probability.</summary>
	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(x))
			return T.Zero;

		var logCumulative = EvaluateLogCumulative(x);

		return NumericUtils.LessThanOrEqual(logCumulative, Logs<T>.NegativeNaturalTwo)
			? logCumulative
			: LogMath.LogOneMinusExp(EvaluateLogSurvival(x));
	}

	private T EvaluateLogCumulative(T x)
	{
		var result = T.NegativeInfinity;
		var logX = T.Log(x);

		for (var i = 0; i < ComponentCount; i++)
		{
			if (T.IsZero(_probabilities[i]))
				continue;

			var exponent = _rates[i] * x;

			var logCumulative = T.IsZero(exponent)
				? _logRates[i] + logX
				: LogMath.LogOneMinusExp(-exponent);

			result = LogMath.LogAddExp(result, _logProbabilities[i] + logCumulative);
		}

		return T.Min(T.Zero, result);
	}

	#endregion

	/// <summary>Calculates the quantile.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathGuard.ThrowIfNotProbability(p);

		if (T.IsZero(p))
			return Minimum;

		if (NumericUtils.AreEqual(p, T.One))
			return Maximum;

		var exponentialQuantile = -T.LogP1(-p);

		if (IsExponential)
			return exponentialQuantile / MinimumRate;

		var upperTail = NumericUtils.GreaterThan(p, Fractions<T>.Half);

		var target = upperTail
			? T.LogP1(-p)
			: T.Log(p);

		bool Predicate(T x)
		{
			return upperTail
				? NumericUtils.LessThanOrEqual(LogSurvivalFunction(x), target)
				: NumericUtils.GreaterThanOrEqual(LogCumulativeDistribution(x), target);
		}

		var lower = exponentialQuantile / MaximumRate;
		var upper = exponentialQuantile / MinimumRate;

		if (T.IsPositiveInfinity(lower))
			return T.PositiveInfinity;

		if (T.IsPositiveInfinity(upper))
			upper = T.BitDecrement(T.PositiveInfinity);

		if (!Predicate(upper))
		{
			upper = T.BitIncrement(upper);

			if (T.IsPositiveInfinity(upper))
				return T.PositiveInfinity;

			if (!Predicate(upper))
			{
				upper = T.BitDecrement(T.PositiveInfinity);

				if (!Predicate(upper))
					return T.PositiveInfinity;
			}
		}

		if (Predicate(lower))
			lower = T.Zero;

		return Bisection.LowerBoundRepresentable(Predicate, lower, upper);
	}

	#region Reliability

	/// <summary>Calculates the survival probability.</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the logarithmic survival probability.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.Zero;

		if (T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		if (IsExponential)
			return -MinimumRate * x;

		var logSurvival = EvaluateLogSurvival(x);

		return NumericUtils.LessThanOrEqual(logSurvival, Logs<T>.NegativeNaturalTwo)
			? logSurvival
			: LogMath.LogOneMinusExp(EvaluateLogCumulative(x));
	}

	/// <summary>Calculates the hazard rate.</summary>
	[Pure]
	public T HazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero))
			return T.Zero;

		if (IsExponential || T.IsPositiveInfinity(x))
			return MinimumRate;

		return T.Clamp(T.Exp(LogHazardFunction(x)), MinimumRate, MaximumRate);
	}

	/// <summary>Calculates the logarithmic hazard rate.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero))
			return T.NegativeInfinity;

		if (IsExponential || T.IsPositiveInfinity(x))
			return _logMinimumRate;

		var numerator = T.NegativeInfinity;
		var denominator = T.NegativeInfinity;

		for (var i = 0; i < ComponentCount; i++)
		{
			if (T.IsZero(_probabilities[i]))
				continue;

			var relativeRate = _rates[i] - MinimumRate;
			var logWeight = T.FusedMultiplyAdd(-relativeRate, x, _logProbabilities[i]);

			numerator = LogMath.LogAddExp(numerator, logWeight + _logRates[i]);
			denominator = LogMath.LogAddExp(denominator, logWeight);
		}

		return T.Clamp(numerator - denominator, _logMinimumRate, _logMaximumRate);
	}

	/// <summary>Calculates the cumulative hazard.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion
}
