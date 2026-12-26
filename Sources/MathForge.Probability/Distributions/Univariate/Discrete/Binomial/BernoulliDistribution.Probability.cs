using System.Numerics;
using MathForge.Numerics;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

public sealed partial class BernoulliDistribution<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
		=> !Contains(x) ? TReal.Zero : _functions.ProbabilityMass(int.CreateChecked(x));

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x) 
		=> !Contains(x) ? TReal.NegativeInfinity : _functions.LogProbabilityMass(int.CreateChecked(x));

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.One;

		return _functions.CumulativeDistribution(int.CreateChecked(x));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x >= Maximum)
			return TReal.Zero;

		return _functions.LogCumulativeDistribution(int.CreateChecked(x));
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);

		if (IsDegenerate || NumericUtils.AreEqual(p, TReal.Zero))
			return Minimum;

		if (NumericUtils.AreEqual(p, TReal.One))
			return Maximum;

		return NumericUtils.LessThanOrEqual(p, Q)
			? TInteger.Zero
			: TInteger.One;
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.One;

		if (x >= Maximum)
			return TReal.Zero;

		return _functions.SurvivalFunction(int.CreateChecked(x));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.NegativeInfinity;

		return _functions.LogSurvivalFunction(int.CreateChecked(x));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x > Maximum)
			return TReal.NaN;

		return _functions.HazardFunction(int.CreateChecked(x));
	}

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public TReal LogHazardFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x > Maximum)
			return TReal.NaN;

		return _functions.LogHazardFunction(int.CreateChecked(x));
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public TReal CumulativeHazardFunction(TInteger x) 
		=> -LogSurvivalFunction(x);

	#endregion
}
