using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Gamma;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

public sealed partial class ErlangDistribution<T> where T : IFloatingPointIeee754<T>
{
	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
		=> T.CreateSaturating(Math.Exp(EvaluateLogDensity(x)));

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
		=> T.CreateSaturating(EvaluateLogDensity(x));

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
		=> T.CreateSaturating(StandardGammaFunctions.CumulativeDistribution(_shape, StandardizeCore(x)));

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero)
			return T.NegativeInfinity;

		var z = StandardizeCore(x);

		if (z != 0.0)
			return T.CreateSaturating(StandardGammaFunctions.LogCumulativeDistribution(_shape, z));

		var logZ = _logRate + Math.Log(double.CreateChecked(x));

		return T.CreateSaturating(_shape * logZ - LogGammaFunction.Calculate(_shape + 1.0));

	}

	private double EvaluateLogDensity(T x)
	{
		if (T.IsNaN(x))
			return double.NaN;

		if (x < T.Zero || T.IsPositiveInfinity(x))
			return double.NegativeInfinity;

		if (x == T.Zero)
			return IsExponential ? _logRate : double.NegativeInfinity;

		var value = double.CreateChecked(x);
		var z = _rate * value;

		if (double.IsPositiveInfinity(z))
			return double.NegativeInfinity;

		if (IsExponential)
			return _logRate - z;

		var logZ = z > 0.0 ? Math.Log(z) : _logRate + Math.Log(value);

		return _logRate + StandardGammaFunctions.LogProbabilityDensity(_shape, z, logZ, _logGamma);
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
			return -T.LogP1(-p) / Rate;

		var quantile = StandardGammaFunctions.Quantile(_shape, double.CreateChecked(p));

		return T.CreateSaturating(quantile / _rate);
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.CreateSaturating(StandardGammaFunctions.SurvivalFunction(_shape, StandardizeCore(x)));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
		=> T.CreateSaturating(StandardGammaFunctions.LogSurvivalFunction(_shape, StandardizeCore(x)));

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x < T.Zero)
			return T.Zero;

		if (IsExponential || T.IsPositiveInfinity(x))
			return Rate;

		return T.CreateSaturating(Math.Exp(EvaluateLogHazard(x)));
	}

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
		=> T.CreateSaturating(EvaluateLogHazard(x));

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	private double EvaluateLogHazard(T x)
	{
		if (T.IsNaN(x))
			return double.NaN;

		if (x < T.Zero)
			return double.NegativeInfinity;

		if (IsExponential || T.IsPositiveInfinity(x))
			return _logRate;

		if (x == T.Zero)
			return double.NegativeInfinity;

		var z = StandardizeCore(x);

		if (z == 0.0)
			return EvaluateLogDensity(x);

		return _logRate + StandardGammaFunctions.LogHazardFunction(_shape, z);
	}

	#endregion
}
