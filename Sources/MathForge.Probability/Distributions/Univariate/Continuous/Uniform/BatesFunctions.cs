using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Uniform;

/// <summary>Evaluates probability functions for the arithmetic mean of independent standard uniform variables.</summary>
public sealed class BatesFunctions<T>
	where T : IFloatingPointIeee754<T>
{
	private static readonly Interval<T> ProbabilityInterval = Interval.Closed(T.Zero, T.One);
	private readonly IrwinHallFunctions<T> _functions;
	private readonly T _n;
	private readonly T _logN;

	/// <summary>Initializes the bates functions.</summary>
	public BatesFunctions(int n)
	{
		MathGuard.ThrowIfNegativeOrZero(n);

		N = n;
		_n = T.CreateChecked(n);
		_logN = T.Log(_n);

		_functions = new IrwinHallFunctions<T>(n);

		StandardDeviation = T.One / T.Sqrt(Numbers<T>.Twelve * _n);
		Moments = new(
			Mean: Fractions<T>.Half,
			Variance: T.One / (Numbers<T>.Twelve * _n),
			Skewness: T.Zero,
			ExcessKurtosis: _functions.Moments.ExcessKurtosis);
	}

	/// <summary>The number of independent uniform terms.</summary>
	public int N { get; }

	/// <summary>Whether all supported values have the same density or mass.</summary>
	public bool IsUniform => N == 1;

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => Fractions<T>.Half;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation { get; }

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	#endregion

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

		if (NumericUtils.LessThan(x, T.Zero) || NumericUtils.GreaterThan(x, T.One))
			return T.NegativeInfinity;

		if (IsUniform)
			return T.Zero;

		if (NumericUtils.AreEqual(x, T.Zero) || NumericUtils.AreEqual(x, T.One))
			return T.NegativeInfinity;

		var reflected = T.Min(x, T.One - x);

		return _logN
			   + _functions.LogProbabilityDensity(reflected * _n);
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public T CumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.One;

		if (IsUniform)
			return x;

		if (NumericUtils.AreEqual(x, Fractions<T>.Half))
			return Fractions<T>.Half;

		return NumericUtils.LessThan(x, Fractions<T>.Half)
			? _functions.CumulativeDistribution(x * _n)
			: -T.ExpM1(_functions.LogCumulativeDistribution((T.One - x) * _n));
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.Zero;

		if (IsUniform)
			return T.Log(x);

		return NumericUtils.LessThanOrEqual(x, Fractions<T>.Half)
			? _functions.LogCumulativeDistribution(x * _n)
			: T.LogP1(-_functions.CumulativeDistribution((T.One - x) * _n));
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNotInRange(p, ProbabilityInterval);

		if (NumericUtils.AreEqual(p, T.Zero) || NumericUtils.AreEqual(p, T.One) || IsUniform)
			return p;

		if (NumericUtils.AreEqual(p, Fractions<T>.Half))
			return Fractions<T>.Half;

		return NumericUtils.LessThan(p, Fractions<T>.Half)
			? _functions.Quantile(p) / _n
			: T.One - _functions.Quantile(T.One - p) / _n;
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.One;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.Zero;

		if (IsUniform)
			return T.One - x;

		if (NumericUtils.AreEqual(x, Fractions<T>.Half))
			return Fractions<T>.Half;

		return NumericUtils.GreaterThanOrEqual(x, Fractions<T>.Half)
			? _functions.CumulativeDistribution((T.One - x) * _n)
			: -T.ExpM1(_functions.LogCumulativeDistribution(x * _n));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.NegativeInfinity;

		if (IsUniform)
			return T.LogP1(-x);

		return NumericUtils.GreaterThanOrEqual(x, Fractions<T>.Half)
			? _functions.LogCumulativeDistribution((T.One - x) * _n)
			: T.LogP1(-_functions.CumulativeDistribution(x * _n));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x) 
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x) || NumericUtils.GreaterThan(x, T.One))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, T.One))
			return T.PositiveInfinity;

		var distance = T.One - x;

		// Exact hazard on the last polynomial segment.
		if (NumericUtils.LessThanOrEqual(distance * _n, T.One))
			return _logN - T.Log(distance);

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return Fractions<T>.Half;
			case 2: return Moments.Variance + Fractions<T>.Quarter;
		}

		if (IsUniform)
			return T.One / (T.CreateChecked(order) + T.One);

		return _functions.ScaledRawMoment(order);
	}

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return Moments.Variance;
		}

		if ((order & 1) != 0)
			return T.Zero;

		return _functions.ScaledCentralMoment(order);
	}

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order) 
		=> _functions.StandardizedMoment(order);

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathGuard.ThrowIfNegativeOrZero(order);
		return UniformCumulants<T>.CalculateScaled(order, -(T.CreateChecked(order) - T.One) * _logN);
	}

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (T.IsInfinity(t))
			return t;

		if (NumericUtils.AreEqual(t, T.Zero))
			return T.Zero;

		var scaled = t / _n;

		if (!(NumericUtils.LessThan(T.Abs(scaled), Fractions<T>.Eighth)))
			return _functions.LogMomentGeneratingFunction(scaled);

		var squared = scaled * scaled;
		var correction =
			T.One / T.CreateChecked(24) + squared *
			(-T.One / T.CreateChecked(2880) + squared *
				(T.One / T.CreateChecked(181440) + squared *
					(-T.One / T.CreateChecked(9676800))));

		return t * Fractions<T>.Half + t * scaled * correction;

	}

	#endregion
}
