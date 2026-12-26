using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Uniform;

public sealed partial class IrwinHallFunctions<T>
	where T : IFloatingPointIeee754<T>
{
	#region Probability Functions

	/// <summary>Evaluates the probability density.</summary>
	[Pure]
	public T ProbabilityDensity(T x) 
		=> T.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the natural logarithm of the probability density.</summary>
	[Pure]
	public T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero) || NumericUtils.GreaterThan(x, _n))
			return T.NegativeInfinity;

		if (IsUniform)
			return T.Zero;

		if (NumericUtils.AreEqual(x, T.Zero) || NumericUtils.AreEqual(x, _n))
			return T.NegativeInfinity;

		var reflected = T.Min(x, _n - x);

		return EvaluateLogDensity(reflected);
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public T CumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, _n))
			return T.One;

		if (IsUniform)
			return x;

		if (NumericUtils.AreEqual(x, Mean))
			return Fractions<T>.Half;

		return NumericUtils.LessThan(x, Mean)
			? T.Exp(EvaluateLogLowerCdf(x))
			: -T.ExpM1(EvaluateLogLowerCdf(_n - x));
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.GreaterThanOrEqual(x, _n))
			return T.Zero;

		if (IsUniform)
			return T.Log(x);

		return NumericUtils.LessThanOrEqual(x, Mean)
			? EvaluateLogLowerCdf(x)
			: T.LogP1(-T.Exp(EvaluateLogLowerCdf(_n - x)));
	}

	private T EvaluateLogDensity(T x)
	{
		if (NumericUtils.LessThanOrEqual(x, T.One))
			return (_n - T.One) * T.Log(x) - _logGammaN;

		var values = EvaluateLogCardinalSplines(N, x);

		return values[0];
	}

	private T EvaluateLogLowerCdf(T x)
	{
		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.GreaterThanOrEqual(x, Mean))
			return -Logs<T>.NaturalTwo;

		if (NumericUtils.LessThanOrEqual(x, T.One))
			return _n * T.Log(x) - _logGammaNPlusOne;

		var values = EvaluateLogCardinalSplines((long)N + 1, x);
		var result = T.NegativeInfinity;

		foreach (var value in values)
			result = LogMath.LogAddExp(result, value);

		return T.Min(result, -Logs<T>.NaturalTwo);
	}

	private static T[] EvaluateLogCardinalSplines(long order, T x)
	{
		var upper = int.CreateChecked(T.Floor(x));
		var values = new T[checked(upper + 2)];

		Array.Fill(values, T.NegativeInfinity);

		// Cardinal B-spline of order one.
		values[upper] = T.Zero;

		for (long k = 2; k <= order; k++)
		{
			var logDenominator = T.Log(T.CreateChecked(k) - T.One);

			for (var j = 0; j <= upper; j++)
			{
				var t = x - T.CreateChecked(j);

				if (NumericUtils.LessThanOrEqual(t, T.Zero) || NumericUtils.GreaterThanOrEqual(t, T.CreateChecked(k)))
				{
					values[j] = T.NegativeInfinity;
					continue;
				}

				var left = T.Log(t) + values[j];
				var right = T.Log(T.CreateChecked(k) - t) + values[j + 1];

				values[j] = LogMath.LogAddExp(left, right) - logDenominator;
			}
		}

		return values;
	}

	#endregion

	#region Quantiles

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNotInRange(p, ProbabilityInterval);

		if (NumericUtils.AreEqual(p, T.Zero))
			return T.Zero;

		if (NumericUtils.AreEqual(p, T.One))
			return _n;

		if (IsUniform)
			return p;

		if (NumericUtils.AreEqual(p, Fractions<T>.Half))
			return Mean;

		return NumericUtils.LessThan(p, Fractions<T>.Half)
			? InverseLowerCdf(p)
			: _n - InverseLowerCdf(T.One - p);
	}

	private T InverseLowerCdf(T probability)
	{
		var logProbability = T.Log(probability);

		// Analytical inverse on the first polynomial segment.
		if (NumericUtils.LessThanOrEqual(logProbability, -_logGammaNPlusOne))
			return T.Exp((logProbability + _logGammaNPlusOne) / _n);

		var low = T.Zero;
		var high = Mean;

		for (var i = 0; i < QuantileIterations; i++)
		{
			var middle = low + (high - low) * Fractions<T>.Half;

			if (NumericUtils.AreEqual(middle, low) || NumericUtils.AreEqual(middle, high))
				break;

			var cumulative = EvaluateLogLowerCdf(middle);

			if (NumericUtils.LessThan(cumulative, logProbability))
				low = middle;
			else
				high = middle;
		}

		return high;
	}

	#endregion

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.One;

		if (NumericUtils.GreaterThanOrEqual(x, _n))
			return T.Zero;

		if (IsUniform)
			return T.One - x;

		if (NumericUtils.AreEqual(x, Mean))
			return Fractions<T>.Half;

		return NumericUtils.GreaterThanOrEqual(x, Mean)
			? T.Exp(EvaluateLogLowerCdf(_n - x))
			: -T.ExpM1(EvaluateLogLowerCdf(x));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, _n))
			return T.NegativeInfinity;

		if (IsUniform)
			return T.LogP1(-x);

		return NumericUtils.GreaterThanOrEqual(x, Mean)
			? EvaluateLogLowerCdf(_n - x)
			: T.LogP1(-T.Exp(EvaluateLogLowerCdf(x)));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x) 
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x) || NumericUtils.GreaterThan(x, _n))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, _n))
			return T.PositiveInfinity;

		// Exact hazard on the last polynomial segment.
		if (NumericUtils.GreaterThanOrEqual(x, _n - T.One))
			return T.Log(_n) - T.Log(_n - x);

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x) 
		=> -LogSurvivalFunction(x);

	#endregion
}
