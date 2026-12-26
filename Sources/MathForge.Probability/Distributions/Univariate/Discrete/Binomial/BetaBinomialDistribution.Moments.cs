using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

public sealed partial class BetaBinomialDistribution<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public TReal RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		return order switch
		{
			0 => TReal.One,
			1 => Mean,
			_ => TReal.Exp(LogRawMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic raw moment.</summary>
	[Pure]
	public TReal LogRawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		return order switch
		{
			0 => TReal.Zero,
			1 => TReal.Log(Mean),
			_ => MomentMath.LogRawMomentFromLogFactorialMoments<TReal>(LogFactorialMoment, order)
		};
	}

	#endregion

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public TReal CentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return TReal.One;
			case 1: return TReal.Zero;
			case 2: return Variance;
		}

		if (IsDegenerate || (IsSymmetric && (order & 1) != 0))
			return TReal.Zero;

		if (order <= 4)
			return MomentMath.CentralMoment(order == 3 ? Skewness : Kurtosis, StandardDeviation, order);

		return MomentMath.CentralMomentFromLogRawMoments(LogRawMoment, order);
	}

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public TReal StandardizedMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return TReal.One;

		if (!(NumericUtils.GreaterThan(Variance, TReal.Zero)))
			return TReal.NaN;

		switch (order)
		{
			case 1: return TReal.Zero;
			case 2: return TReal.One;
			case 3: return Skewness;
			case 4: return Kurtosis;
		}

		if (IsSymmetric && (order & 1) != 0)
			return TReal.Zero;

		return MomentMath.LogStandardizedMomentFromLogRawMoments(LogRawMoment, order).ToValue();
	}

	#region Factorial Moments

	/// <summary>Calculates a falling factorial moment.</summary>
	[Pure]
	public TReal FactorialMoment(int order)
		=> BetaBinomialFunctions.FactorialMoment(_trialCount, Alpha, Beta, order);

	/// <summary>Calculates a logarithmic falling factorial moment.</summary>
	[Pure]
	public TReal LogFactorialMoment(int order)
		=> BetaBinomialFunctions.LogFactorialMoment(_trialCount, Alpha, Beta, order);

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public TReal Cumulant(int order)
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		switch (order)
		{
			case 1: return Mean;
			case 2: return Variance;
		}

		if (IsDegenerate || (IsSymmetric && (order & 1) != 0))
			return TReal.Zero;

		return MomentMath.LogScaleCentralMoment(StandardizedCumulant(order), TReal.Log(StandardDeviation), order);
	}

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public TReal StandardizedCumulant(int order)
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		if (!(NumericUtils.GreaterThan(Variance, TReal.Zero)))
			return TReal.NaN;

		switch (order)
		{
			case 1: return TReal.Zero;
			case 2: return TReal.One;
			case 3: return Skewness;
			case 4: return ExcessKurtosis;
		}

		if (IsSymmetric && (order & 1) != 0)
			return TReal.Zero;

		return MomentMath.CumulantFromCentralMoments(StandardizedMoment, order);
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the probability generating function.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
		=> BetaBinomialFunctions.ProbabilityGeneratingFunction(_trialCount, Alpha, Beta, z);

	/// <summary>Calculates the logarithmic probability generating function.</summary>
	[Pure]
	public TReal LogProbabilityGeneratingFunction(TReal z)
		=> BetaBinomialFunctions.LogProbabilityGeneratingFunction(_trialCount, Alpha, Beta, z);

	#endregion
}
