using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

public sealed partial class ErlangDistribution<T> where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
		=> T.Exp(EvaluateLogDensity(x));

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
		=> EvaluateLogDensity(x);

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
		=> StandardGammaFunctions.CumulativeDistribution(_shape, StandardizeCore(x));

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.NegativeInfinity;

		var z = StandardizeCore(x);

		if (!NumericUtils.AreEqual(z, T.Zero))
			return StandardGammaFunctions.LogCumulativeDistribution(_shape, z);

		var logZ = _logRate + T.Log(x);

		return _shape * logZ - LogGammaFunction.Calculate(_shape + T.One);

	}

	private T EvaluateLogDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero) || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, T.Zero))
			return IsExponential ? _logRate : T.NegativeInfinity;

		var value = x;
		var z = _rate * value;

		if (T.IsPositiveInfinity(z))
			return T.NegativeInfinity;

		if (IsExponential)
			return _logRate - z;

		var logZ = NumericUtils.GreaterThan(z, T.Zero) ? T.Log(z) : _logRate + T.Log(value);

		return _logRate + StandardGammaFunctions.LogProbabilityDensity(_shape, z, logZ, _logGamma);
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
			return -T.LogP1(-p) / Rate;

		var quantile = StandardGammaFunctions.Quantile(_shape, p);

		return quantile / _rate;
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> StandardGammaFunctions.SurvivalFunction(_shape, StandardizeCore(x));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
		=> StandardGammaFunctions.LogSurvivalFunction(_shape, StandardizeCore(x));

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero))
			return T.Zero;

		if (IsExponential || T.IsPositiveInfinity(x))
			return Rate;

		return T.Exp(EvaluateLogHazard(x));
	}

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
		=> EvaluateLogHazard(x);

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	private T EvaluateLogHazard(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero))
			return T.NegativeInfinity;

		if (IsExponential || T.IsPositiveInfinity(x))
			return _logRate;

		if (NumericUtils.AreEqual(x, T.Zero))
			return T.NegativeInfinity;

		var z = StandardizeCore(x);

		if (NumericUtils.AreEqual(z, T.Zero))
			return EvaluateLogDensity(x);

		return _logRate + StandardGammaFunctions.LogHazardFunction(_shape, z);
	}

	#endregion
}
