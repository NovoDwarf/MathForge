using System.Numerics;
using MathForge.Numerics;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

public sealed partial class GammaDistribution<T>
	where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
	{
		var logDensity = CalculateLogDensity(x);
		return T.Exp(logDensity);
	}

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
		=> CalculateLogDensity(x);

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
		=> StandardGammaFunctions.CumulativeDistribution(_shape, Standardize(x));

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
		=> StandardGammaFunctions.LogCumulativeDistribution(_shape, Standardize(x));

	private T CalculateLogDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero) || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, T.Zero))
		{
			if (NumericUtils.LessThan(Shape, T.One))
				return T.PositiveInfinity;

			if (NumericUtils.GreaterThan(Shape, T.One))
				return T.NegativeInfinity;

			return -_logScale;
		}

		var value = x;
		var z = value / _scale;

		var logZ = NumericUtils.GreaterThan(z, T.Zero) && T.IsFinite(z)
			? T.Log(z)
			: T.Log(value) - _logScale;

		return StandardGammaFunctions.LogProbabilityDensity(_shape, z, logZ, _logGamma) - _logScale;
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override T Quantile(T p)
	{
		ValidateProbability(p);

		if (NumericUtils.AreEqual(p, T.Zero))
			return Minimum;

		if (NumericUtils.AreEqual(p, T.One))
			return Maximum;

		if (IsExponential)
			return -Scale * T.LogP1(-p);

		var quantile = StandardGammaFunctions.Quantile(_shape, p);

		return quantile * _scale;
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> StandardGammaFunctions.SurvivalFunction(_shape, Standardize(x));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
		=> StandardGammaFunctions.LogSurvivalFunction(_shape, Standardize(x));

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(CalculateLogHazard(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
		=> CalculateLogHazard(x);

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	private T CalculateLogHazard(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero))
			return T.NegativeInfinity;

		if (IsExponential || T.IsPositiveInfinity(x))
			return -_logScale;

		return StandardGammaFunctions.LogHazardFunction(_shape, Standardize(x)) - _logScale;
	}

	#endregion
}
