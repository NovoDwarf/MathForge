using System.Numerics;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

public sealed partial class BenfordDistribution<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
	{
		if (!Contains(x))
			return TReal.Zero;

		return TReal.CreateSaturating(BenfordFunctions.ProbabilityMass(int.CreateChecked(x), Radix));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
	{
		if (!Contains(x))
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(BenfordFunctions.LogProbabilityMass(int.CreateChecked(x), Radix));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.One;

		return TReal.CreateSaturating(BenfordFunctions.CumulativeDistribution(int.CreateChecked(x), Radix));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x >= Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(BenfordFunctions.LogCumulativeDistribution(int.CreateChecked(x), Radix));
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);

		if (p == TReal.Zero || IsDegenerate)
			return Minimum;

		if (p == TReal.One)
			return Maximum;

		return TInteger.CreateChecked(BenfordFunctions.Quantile(double.CreateChecked(p), Radix));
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

		return TReal.CreateSaturating(BenfordFunctions.SurvivalFunction(int.CreateChecked(x), Radix));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(BenfordFunctions.LogSurvivalFunction(int.CreateChecked(x), Radix));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x > Maximum)
			return TReal.NaN;

		return TReal.CreateSaturating(BenfordFunctions.HazardFunction(int.CreateChecked(x), Radix));
	}

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public TReal LogHazardFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x > Maximum)
			return TReal.NaN;

		return TReal.CreateSaturating(BenfordFunctions.LogHazardFunction(int.CreateChecked(x), Radix));
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public TReal CumulativeHazardFunction(TInteger x) 
		=> -LogSurvivalFunction(x);

	#endregion
}
