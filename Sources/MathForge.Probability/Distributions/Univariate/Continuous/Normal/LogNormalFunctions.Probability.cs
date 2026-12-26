using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

public sealed partial class LogNormalFunctions<T>
	where T : IFloatingPointIeee754<T>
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

		if (NumericUtils.LessThanOrEqual(x, T.Zero) || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		var logX = T.Log(x);
		var z = StandardizeLog(logX);

		return StandardNormalFunctions.LogProbabilityDensity(z) - logX - _logScale;
	}

	/// <summary>Calculates the cumulative distribution function.</summary>
	[Pure]
	public T CumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.Zero;

		if (T.IsPositiveInfinity(x))
			return T.One;

		return StandardNormalFunctions.CumulativeDistribution(StandardizeLog(T.Log(x)));
	}

	/// <summary>Calculates the logarithmic cumulative distribution function.</summary>
	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(x))
			return T.Zero;

		return StandardNormalFunctions.LogCumulativeDistribution(StandardizeLog(T.Log(x)));
	}

	#endregion

	/// <summary>Calculates the quantile.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathGuard.ThrowIfNotProbability(p);

		if (T.IsZero(p))
			return T.Zero;

		if (NumericUtils.AreEqual(p, T.One))
			return T.PositiveInfinity;

		if (NumericUtils.AreEqual(p, Fractions<T>.Half))
			return Median;

		return TransformNormal(
			StandardNormalFunctions.Quantile(p));
	}

	#region Reliability

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public T SurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.One;

		if (T.IsPositiveInfinity(x))
			return T.Zero;

		return StandardNormalFunctions.SurvivalFunction(StandardizeLog(T.Log(x)));
	}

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

		return StandardNormalFunctions.LogSurvivalFunction(StandardizeLog(T.Log(x)));
	}

	/// <summary>Calculates the hazard rate.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the logarithmic hazard rate.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero) || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		var logX = T.Log(x);
		var z = StandardizeLog(logX);

		if (!T.IsPositiveInfinity(z))
			return StandardNormalFunctions.LogHazardFunction(z) - logX - _logScale;

		var logDifference = CalculateLogPositiveDifference(logX, Location);

		return logDifference - Numbers<T>.Two * _logScale - logX;
	}

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion
}
