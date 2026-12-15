using System.Numerics;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

public sealed partial class GammaDistribution<T>
	where T : IFloatingPointIeee754<T>
{
	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
	{
		var logDensity = CalculateLogDensity(x);
		return T.CreateSaturating(Math.Exp(logDensity));
	}

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
		=> T.CreateSaturating(CalculateLogDensity(x));

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
		=> T.CreateSaturating(StandardGammaFunctions.CumulativeDistribution(_shape, Standardize(x)));

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
		=> T.CreateSaturating(StandardGammaFunctions.LogCumulativeDistribution(_shape, Standardize(x)));

	private double CalculateLogDensity(T x)
	{
		if (T.IsNaN(x))
			return double.NaN;

		if (x < T.Zero || T.IsPositiveInfinity(x))
			return double.NegativeInfinity;

		if (x == T.Zero)
		{
			if (Shape < T.One)
				return double.PositiveInfinity;

			if (Shape > T.One)
				return double.NegativeInfinity;

			return -_logScale;
		}

		var value = double.CreateChecked(x);
		var z = value / _scale;

		var logZ = z > 0.0 && double.IsFinite(z)
			? Math.Log(z)
			: Math.Log(value) - _logScale;

		return StandardGammaFunctions.LogProbabilityDensity(_shape, z, logZ, _logGamma) - _logScale;
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override T Quantile(T p)
	{
		ValidateProbability(p);

		if (p == T.Zero)
			return Minimum;

		if (p == T.One)
			return Maximum;

		if (IsExponential)
			return -Scale * T.LogP1(-p);

		var quantile = StandardGammaFunctions.Quantile(_shape, double.CreateChecked(p));

		return T.CreateSaturating(quantile * _scale);
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.CreateSaturating(StandardGammaFunctions.SurvivalFunction(_shape, Standardize(x)));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
		=> T.CreateSaturating(StandardGammaFunctions.LogSurvivalFunction(_shape, Standardize(x)));

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.CreateSaturating(Math.Exp(CalculateLogHazard(x)));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
		=> T.CreateSaturating(CalculateLogHazard(x));

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	private double CalculateLogHazard(T x)
	{
		if (T.IsNaN(x))
			return double.NaN;

		if (x < T.Zero)
			return double.NegativeInfinity;

		if (IsExponential || T.IsPositiveInfinity(x))
			return -_logScale;

		return StandardGammaFunctions.LogHazardFunction(_shape, Standardize(x)) - _logScale;
	}

	#endregion
}
