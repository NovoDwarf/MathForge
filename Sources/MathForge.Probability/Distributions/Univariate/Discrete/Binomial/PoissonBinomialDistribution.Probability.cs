using System.Numerics;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

public sealed partial class PoissonBinomialDistribution<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.Zero;

		if (IsDegenerate)
			return TReal.One;

		return TReal.CreateSaturating(_table.Value.ProbabilityMass(GetIndex(x)));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NegativeInfinity;

		if (IsDegenerate)
			return TReal.Zero;

		return TReal.CreateSaturating(_table.Value.LogProbabilityMass(GetIndex(x)));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.One;

		return TReal.CreateSaturating(_table.Value.CumulativeDistribution(GetIndex(x)));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x >= Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(_table.Value.LogCumulativeDistribution(GetIndex(x)));
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);

		if (IsDegenerate || p == TReal.Zero)
			return Minimum;

		if (p == TReal.One)
			return Maximum;

		var index = _table.Value.Quantile(
			double.CreateChecked(p));

		return TInteger.CreateChecked(_offset + index);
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

		return TReal.CreateSaturating(_table.Value.SurvivalFunction(GetIndex(x)));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(_table.Value.LogSurvivalFunction(GetIndex(x)));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NaN;

		if (x == Maximum)
			return TReal.One;

		return TReal.CreateSaturating(_table.Value.HazardFunction(GetIndex(x)));
	}

	#endregion
}
