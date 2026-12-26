using System.Numerics;
using MathForge.Intervals;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.StudentT;

public sealed partial class StudentTFunctions<T>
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
		=> LogProbabilityDensity(DegreesOfFreedom, Standardize(x), _logNormalization) - _logScale;

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public T CumulativeDistribution(T x)
		=> CumulativeDistribution(DegreesOfFreedom, Standardize(x));

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public T LogCumulativeDistribution(T x) 
		=> LogCumulativeDistribution(DegreesOfFreedom, Standardize(x));

	/// <summary>Evaluates the probability density.</summary>
	[Pure]
	public static T ProbabilityDensity(T nu, T x) 
		=> T.Exp(LogProbabilityDensity(nu, x));

	/// <summary>Calculates the natural logarithm of the probability density.</summary>
	[Pure]
	public static T LogProbabilityDensity(T nu, T x) 
		=> LogProbabilityDensity(nu, x, LogNormalization(nu));

	/// <summary>Calculates the natural logarithm of the probability density.</summary>
	[Pure]
	internal static T LogProbabilityDensity(T nu, T x, T logNormalization)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsInfinity(x))
			return T.NegativeInfinity;

		var absoluteX = T.Abs(x);

		if (NumericUtils.AreEqual(absoluteX, T.Zero))
			return logNormalization;

		var logRatio = Numbers<T>.Two * T.Log(absoluteX) - T.Log(nu);
		var logTerm = NumericUtils.GreaterThan(logRatio, T.Zero)
			? logRatio + T.LogP1(T.Exp(-logRatio))
			: T.LogP1(T.Exp(logRatio));

		return logNormalization - (Fractions<T>.Half * nu + Fractions<T>.Half) * logTerm;
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public static T CumulativeDistribution(T nu, T x)
	{
		ValidateDegreesOfFreedom(nu);

		switch (x)
		{
			case var _ when T.IsNaN(x): return T.NaN;
			case var _ when NumericUtils.AreEqual(x, T.Zero): return Fractions<T>.Half;
			default:
			{
				var tail = TailProbability(nu, T.Abs(x));
				return NumericUtils.LessThan(x, T.Zero) ? tail : T.One - tail;
			}
		}
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public static T LogCumulativeDistribution(T nu, T x)
	{
		ValidateDegreesOfFreedom(nu);

		if (T.IsNaN(x))
			return T.NaN;

		var logTail = LogTailProbability(nu, T.Abs(x));

		return NumericUtils.LessThanOrEqual(x, T.Zero)
			? logTail
			: T.LogP1(-T.Exp(logTail));
	}

	private static T TailProbability(T nu, T absoluteX) 
		=> T.Exp(LogTailProbability(nu, absoluteX));

	private static T LogTailProbability(T nu, T absoluteX)
	{
		if (NumericUtils.AreEqual(absoluteX, T.Zero))
			return -Logs<T>.NaturalTwo;

		if (T.IsPositiveInfinity(absoluteX))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(nu, T.One))
		{
			var tail = NumericUtils.GreaterThan(absoluteX, T.One)
				? T.AtanPi(T.One / absoluteX)
				: Fractions<T>.Half - T.AtanPi(absoluteX);

			return T.Log(tail);
		}

		var logRatio = Numbers<T>.Two * T.Log(absoluteX) - T.Log(nu);
		var halfNu = nu * Fractions<T>.Half;

		// For small arguments use the complementary
		// beta representation to preserve precision.
		if (NumericUtils.LessThan(logRatio, T.Zero))
		{
			var ratio = T.Exp(logRatio);
			var y = ratio / (T.One + ratio);
			var central = RegularizedIncompleteBetaFunction.Calculate(y, Fractions<T>.Half, halfNu);

			central = T.Clamp(central, T.Zero, T.One);

			return -Logs<T>.NaturalTwo + T.LogP1(-central);
		}

		var inverseRatio = T.Exp(-logRatio);
		var logU = -logRatio - T.LogP1(inverseRatio);
		var u = T.Exp(logU);

		// Small-u asymptotic approximation.
		if (NumericUtils.AreEqual(u, T.Zero) || NumericUtils.LessThan(u, T.CreateChecked(1e-100)))
		{
			var logBeta = LogBetaFunction.Calculate(halfNu, Fractions<T>.Half);
			return halfNu * logU - T.Log(halfNu) - logBeta - Logs<T>.NaturalTwo;
		}

		var beta = RegularizedIncompleteBetaFunction.Calculate(u, halfNu, Fractions<T>.Half);
		return T.Log(T.Clamp(beta, T.Zero, T.One)) - Logs<T>.NaturalTwo;
	}

	#endregion

	#region Quantiles

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNotInRange(p, Interval.Closed(T.Zero, T.One));

		if (NumericUtils.AreEqual(p, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(p, T.One))
			return T.PositiveInfinity;

		if (NumericUtils.AreEqual(p, Fractions<T>.Half))
			return Location;

		return Destandardize(Quantile(DegreesOfFreedom, p));
	}

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public static T Quantile(T nu, T p)
	{
		ValidateDegreesOfFreedom(nu);

		MathGuard.ThrowIfNotProbability(p);

		if (NumericUtils.AreEqual(p, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(p, T.One))
			return T.PositiveInfinity;

		if (NumericUtils.AreEqual(p, Fractions<T>.Half))
			return T.Zero;

		var tail = NumericUtils.LessThan(p, Fractions<T>.Half)
			? p
			: T.One - p;

		if (NumericUtils.AreEqual(nu, T.One))
		{
			var value = NumericUtils.LessThan(tail, Fractions<T>.Quarter)
				? T.One / T.TanPi(tail)
				: T.TanPi(Fractions<T>.Half - tail);

			return NumericUtils.LessThan(p, Fractions<T>.Half) ? -value : value;
		}

		var logTarget = T.Log(tail);

		var low = T.Zero;
		var high = T.One;

		while (NumericUtils.GreaterThan(LogTailProbability(nu, high), logTarget))
		{
			low = high;

			if (NumericUtils.GreaterThanOrEqual(high, T.BitDecrement(T.PositiveInfinity) / Numbers<T>.Two))
			{
				high = T.BitDecrement(T.PositiveInfinity);

				if (NumericUtils.GreaterThan(LogTailProbability(nu, high), logTarget))
					return NumericUtils.LessThan(p, Fractions<T>.Half) ? T.NegativeInfinity : T.PositiveInfinity;

				break;
			}

			high *= Numbers<T>.Two;
		}

		for (var i = 0; i < QuantileIterations; i++)
		{
			var middle = low + (high - low) * Fractions<T>.Half;

			if (NumericUtils.AreEqual(middle, low) || NumericUtils.AreEqual(middle, high))
				break;

			var logTail = LogTailProbability(nu, middle);

			if (NumericUtils.GreaterThan(logTail, logTarget))
				low = middle;
			else
				high = middle;
		}

		return NumericUtils.LessThan(p, Fractions<T>.Half) ? -high : high;
	}

	#endregion

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x) 
		=> SurvivalFunction(DegreesOfFreedom, Standardize(x));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x) 
		=> LogSurvivalFunction(DegreesOfFreedom, Standardize(x));

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x) 
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsInfinity(x))
			return T.NegativeInfinity;

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x) 
		=> -LogSurvivalFunction(x);

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public static T SurvivalFunction(T nu, T x) 
		=> CumulativeDistribution(nu, -x);

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public static T LogSurvivalFunction(T nu, T x) 
		=> LogCumulativeDistribution(nu, -x);

	#endregion
}
