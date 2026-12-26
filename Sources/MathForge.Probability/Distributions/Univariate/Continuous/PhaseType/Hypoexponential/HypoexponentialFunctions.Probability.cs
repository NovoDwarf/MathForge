using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType.Hypoexponential;

public sealed partial class HypoexponentialFunctions<T> where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	#region Probability Functions

	/// <summary>Evaluates the probability functions.</summary>
	[Pure]
	public HypoexponentialEvaluation<T> Evaluate(T x)
		=> HypoexponentialTransitions.Evaluate<T>(_rates.Span, x);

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
			return T.FusedMultiplyAdd(-MinimumRate, x, _rates.LogMinimum);
		
		if (T.IsZero(x))
			return T.NegativeInfinity;

		return Evaluate(x).LogDensity;
	}

	/// <summary>Calculates the cumulative distribution function.</summary>
	[Pure]
	public T CumulativeDistribution(T x)
		=> T.Exp(LogCumulativeDistribution(x));

	/// <summary>
	/// Calculates the logarithmic cumulative distribution function.
	/// </summary>
	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(x))
			return T.Zero;

		if (!IsExponential)
			return Evaluate(x).LogCdf;
		
		var exponent = MinimumRate * x;

		return T.IsZero(exponent)
			? _rates.LogMinimum + T.Log(x)
			: LogMath.LogOneMinusExp(-exponent);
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

		var exponential = -T.LogP1(-p);

		if (IsExponential)
			return exponential / MinimumRate;

		var gamma = StandardGammaFunctions.Quantile(T.CreateChecked(StageCount), p);

		if (IsErlang)
			return gamma / MinimumRate;

		var upperTail = NumericUtils.GreaterThan(p, Fractions<T>.Half);

		var target = upperTail
			? T.LogP1(-p)
			: T.Log(p);

		bool Predicate(T x)
		{
			var evaluation = Evaluate(x);

			return upperTail
				? NumericUtils.LessThanOrEqual(evaluation.LogSurvival, target)
				: NumericUtils.GreaterThanOrEqual(evaluation.LogCdf, target);
		}

		var lower = T.Max(exponential / MinimumRate, gamma / MaximumRate);
		var upper = gamma / MinimumRate;

		if (T.IsPositiveInfinity(lower))
			return T.PositiveInfinity;

		if (T.IsPositiveInfinity(upper))
			upper = T.BitDecrement(T.PositiveInfinity);

		if (Predicate(lower))
			lower = T.Zero;

		upper = T.Max(lower, upper);

		if (T.IsZero(upper))
			upper = Floats<T>.MinPositive;

		while (!Predicate(upper))
		{
			lower = upper;

			if (NumericUtils.GreaterThanOrEqual(upper, T.BitDecrement(T.PositiveInfinity) / Numbers<T>.Two))
			{
				upper = T.BitDecrement(T.PositiveInfinity);

				if (!Predicate(upper))
					return T.PositiveInfinity;

				break;
			}

			upper *= Numbers<T>.Two;
		}

		return Bisection.LowerBoundRepresentable(Predicate, lower, upper);
	}

	#region Reliability

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the logarithmic survival function.</summary>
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

		return Evaluate(x).LogSurvival;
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

		return T.Min(
			MinimumRate,
			T.Exp(LogHazardFunction(x)));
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
			return _rates.LogMinimum;

		if (T.IsZero(x))
			return T.NegativeInfinity;

		if (IsErlang)
			return CalculateErlangLogHazard(x);

		var evaluation = Evaluate(x);

		return T.Min(_rates.LogMinimum, evaluation.LogDensity - evaluation.LogSurvival);
	}

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	/// <summary>Calculates the logarithmic cumulative hazard.</summary>
	[Pure]
	public T LogCumulativeHazardFunction(T x)
		=> T.Log(CumulativeHazardFunction(x));

	private T CalculateErlangLogHazard(T x)
	{
		var logZ = _rates.LogMinimum + T.Log(x);

		var logTerm = T.Zero;
		var logSum = T.Zero;

		for (var k = StageCount - 1; k > 0; k--)
		{
			logTerm += T.Log(T.CreateChecked(k)) - logZ;

			logSum = LogMath.LogAddExp(logSum, logTerm);
		}

		return _rates.LogMinimum - logSum;
	}

	#endregion
}
