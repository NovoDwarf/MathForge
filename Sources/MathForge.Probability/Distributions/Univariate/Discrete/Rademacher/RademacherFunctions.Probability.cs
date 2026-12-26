using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Rademacher;

public sealed partial class RademacherFunctions<T>
	where T : IFloatingPointIeee754<T>
{
	#region Probability Functions

	/// <summary>Calculates the probability mass.</summary>
	[Pure]
	public T ProbabilityMass<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x == TInteger.NegativeOne)
			return Q;

		if (x == TInteger.One)
			return P;

		return T.Zero;
	}

	/// <summary>Calculates the logarithmic probability mass.</summary>
	[Pure]
	public T LogProbabilityMass<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x == TInteger.NegativeOne)
			return _logQ;

		if (x == TInteger.One)
			return _logP;

		return T.NegativeInfinity;
	}

	/// <summary>Calculates the cumulative distribution function.</summary>
	[Pure]
	public T CumulativeDistribution<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x < TInteger.NegativeOne)
			return T.Zero;

		return x < TInteger.One ? Q : T.One;
	}

	/// <summary>Calculates the logarithmic cumulative distribution function.</summary>
	[Pure]
	public T LogCumulativeDistribution<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x < TInteger.NegativeOne)
			return T.NegativeInfinity;

		return x < TInteger.One ? _logQ : T.Zero;
	}

	#endregion

	/// <summary>Calculates the quantile of the distribution.</summary>
	[Pure]
	public TInteger Quantile<TInteger>(T probability) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		MathGuard.ThrowIfNotProbability(probability);

		if (IsDegenerate || T.IsZero(probability))
			return Minimum<TInteger>();

		if (NumericUtils.AreEqual(probability, T.One))
			return Maximum<TInteger>();

		return NumericUtils.LessThanOrEqual(probability, Q)
			? TInteger.NegativeOne
			: TInteger.One;
	}

	#region Reliability

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public T SurvivalFunction<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x < TInteger.NegativeOne)
			return T.One;

		return x < TInteger.One ? P : T.Zero;
	}

	/// <summary>Calculates the logarithmic survival function.</summary>
	[Pure]
	public T LogSurvivalFunction<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x < TInteger.NegativeOne)
			return T.Zero;

		return x < TInteger.One ? _logP : T.NegativeInfinity;
	}

	/// <summary>Calculates the discrete hazard function.</summary>
	[Pure]
	public T HazardFunction<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x < Minimum<TInteger>() || x > Maximum<TInteger>())
			return T.NaN;

		if (x == TInteger.NegativeOne)
			return Q;

		if (x == TInteger.One)
			return T.One;

		return T.Zero;
	}

	/// <summary>Calculates the logarithmic discrete hazard function.</summary>
	[Pure]
	public T LogHazardFunction<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		if (x < Minimum<TInteger>() || x > Maximum<TInteger>())
			return T.NaN;

		if (x == TInteger.NegativeOne)
			return _logQ;

		if (x == TInteger.One)
			return T.Zero;

		return T.NegativeInfinity;
	}

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public T CumulativeHazardFunction<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
		=> -LogSurvivalFunction(x);

	/// <summary>Calculates the logarithmic cumulative hazard function.</summary>
	[Pure]
	public T LogCumulativeHazardFunction<TInteger>(TInteger x) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
		=> T.Log(CumulativeHazardFunction(x));

	#endregion
}
