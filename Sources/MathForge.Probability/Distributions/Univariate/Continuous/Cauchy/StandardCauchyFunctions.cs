using System.Numerics;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Cauchy;

/// <summary>Evaluates probability functions for the standard cauchy distribution.</summary>
public static class StandardCauchyFunctions
{
	#region Probability Functions

	/// <summary>Evaluates the probability density.</summary>
	[Pure]
	public static T ProbabilityDensity<T>(T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the natural logarithm of the probability density.</summary>
	[Pure]
	public static T LogProbabilityDensity<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		return -Maths<T>.LnPi - LogQuadraticTerm(T.Log(T.Abs(x)));
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public static T CumulativeDistribution<T>(T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogCumulativeDistribution(x));

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		var logTail = LogTail(T.Log(T.Abs(x)));

		return NumericUtils.LessThanOrEqual(x, T.Zero)
			? logTail
			: LogMath.LogOneMinusExp(logTail);
	}

	#endregion

	#region Quantiles

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public static T Quantile<T>(T p) where T : IFloatingPointIeee754<T>
		=> Quantile(p, T.Zero, T.One);

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public static T Quantile<T>(T p, T location, T scale)
		where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNotFinite(location);
		MathGuard.ThrowIfNotFinite(scale);

		MathGuard.ThrowIfNotInRange(p, Interval.Closed(T.Zero, T.One));
		MathGuard.ThrowIfNegativeOrZero(scale);

		if (NumericUtils.AreEqual(p, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(p, T.One))
			return T.PositiveInfinity;

		var half = Fractions<T>.Half;

		if (NumericUtils.AreEqual(p, half))
			return location;

		var lower = NumericUtils.LessThan(p, half);
		var tail = lower ? p : T.One - p;

		if (NumericUtils.LessThan(tail, half * half))
		{
			var tangent = T.TanPi(tail);
			var offset = scale / tangent;

			return lower
				? location - offset
				: location + offset;
		}

		var z = T.TanPi(half - tail);

		if (lower)
			z = -z;

		return T.FusedMultiplyAdd(scale, z, location);
	}

	#endregion

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public static T SurvivalFunction<T>(T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public static T LogSurvivalFunction<T>(T x) where T : IFloatingPointIeee754<T>
		=> LogCumulativeDistribution(-x);

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public static T HazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public static T LogHazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsInfinity(x))
			return T.NegativeInfinity;

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public static T CumulativeHazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
		=> -LogSurvivalFunction(x);

	#endregion

	#region Calculations

	/// <summary>Calculates the natural logarithm of the quadratic term.</summary>
	[Pure]
	public static T LogQuadraticTerm<T>(T logAbsoluteX) where T : IFloatingPointIeee754<T>
		=> LogMath.Softplus(Numbers<T>.Two * logAbsoluteX);

	/// <summary>Calculates the natural logarithm of the tail.</summary>
	[Pure]
	public static T LogTail<T>(T logAbsoluteX) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(logAbsoluteX))
			return T.NaN;

		var half = Fractions<T>.Half;

		if (NumericUtils.LessThanOrEqual(logAbsoluteX, T.Zero))
		{
			var x = T.Exp(logAbsoluteX);
			return T.Log(half - T.AtanPi(x));
		}

		var inverse = T.Exp(-logAbsoluteX);

		if (NumericUtils.AreEqual(inverse, T.Zero) || !T.IsNormal(inverse))
			return -logAbsoluteX - Maths<T>.LnPi;

		var tail = T.AtanPi(inverse);

		if (NumericUtils.AreEqual(tail, T.Zero) || !T.IsNormal(tail))
			return -logAbsoluteX - Maths<T>.LnPi;

		return T.Log(tail);
	}

	#endregion
}
