using System.Numerics;
using MathForge.Numerics;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

public sealed partial class BenfordDistribution<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x) 
		=> !Contains(x) 
			? TReal.Zero 
			: BenfordFunctions<TReal>.ProbabilityMass(int.CreateChecked(x), Radix);

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x) 
		=> !Contains(x)
			? TReal.NegativeInfinity
			: BenfordFunctions<TReal>.LogProbabilityMass(int.CreateChecked(x), Radix);

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.One;

		return BenfordFunctions<TReal>.CumulativeDistribution(int.CreateChecked(x), Radix);
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x >= Maximum)
			return TReal.Zero;

		return BenfordFunctions<TReal>.LogCumulativeDistribution(int.CreateChecked(x), Radix);
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);

		if (NumericUtils.AreEqual(p, TReal.Zero) || IsDegenerate)
			return Minimum;

		if (NumericUtils.AreEqual(p, TReal.One))
			return Maximum;

		return TInteger.CreateChecked(BenfordFunctions<TReal>.Quantile(p, Radix));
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

		return BenfordFunctions<TReal>.SurvivalFunction(int.CreateChecked(x), Radix);
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.NegativeInfinity;

		return BenfordFunctions<TReal>.LogSurvivalFunction(int.CreateChecked(x), Radix);
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x > Maximum)
			return TReal.NaN;

		return BenfordFunctions<TReal>.HazardFunction(int.CreateChecked(x), Radix);
	}

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public TReal LogHazardFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x > Maximum)
			return TReal.NaN;

		return BenfordFunctions<TReal>.LogHazardFunction(int.CreateChecked(x), Radix);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public TReal CumulativeHazardFunction(TInteger x)
		=> -LogSurvivalFunction(x);

	#endregion
}
