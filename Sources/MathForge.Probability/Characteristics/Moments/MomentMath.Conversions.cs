using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Characteristics.Moments;

public static partial class MomentMath
{
	/// <summary>Calculates moment characteristics from central moments.</summary>
	[Pure]
	public static UnivariateMoments<T> FromCentralMoments<T>(T mean, T mu2, T mu3, T mu4) where T : IFloatingPointIeee754<T>
	{
		if (T.IsZero(mu2))
			return UnivariateMoments<T>.Degenerate(mean);

		return new UnivariateMoments<T>(
			mean,
			mu2,
			Skewness(mu3, mu2),
			ExcessKurtosis(mu4, mu2));
	}

	/// <summary>Calculates moment characteristics from raw moments.</summary>
	[Pure]
	public static UnivariateMoments<T> FromRawMoments<T>(T m1, T m2, T m3, T m4) where T : IFloatingPointIeee754<T>
	{
		return FromCentralMoments(
			m1,
			VarianceFromRawMoments(m1, m2),
			ThirdCentralMoment(m1, m2, m3),
			FourthCentralMoment(m1, m2, m3, m4));
	}

	/// <summary>Calculates moment characteristics from cumulants.</summary>
	[Pure]
	public static UnivariateMoments<T> FromCumulants<T>(T k1, T k2, T k3, T k4) where T : IFloatingPointIeee754<T>
	{
		if (T.IsZero(k2))
			return UnivariateMoments<T>.Degenerate(k1);

		return new UnivariateMoments<T>(k1, k2, Skewness(k3, k2), Kurtosis(k4, k2));
	}

	/// <summary>Calculates moment characteristics from falling factorial moments.</summary>
	[Pure]
	public static UnivariateMoments<T> FromFactorialMoments<T>(T f1, T f2, T f3, T f4) where T : IFloatingPointIeee754<T>
	{
		var m1 = f1;
		var m2 = f1 + f2;
		var m3 = f1 + Numbers<T>.Three * f2 + f3;
		var m4 = f1 + Numbers<T>.Seven * f2 + Numbers<T>.Six * f3 + f4;

		return FromRawMoments(m1, m2, m3, m4);
	}

	/// <summary>
	/// Calculates moment characteristics from logarithmic raw moments.
	/// </summary>
	/// <remarks>
	/// Intended for nonnegative random variables.
	/// </remarks>
	[Pure]
	public static UnivariateMoments<T> FromLogRawMoments<T>(T l1, T l2, T l3, T l4) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNegativeInfinity(l1) && T.IsNegativeInfinity(l2) && T.IsNegativeInfinity(l3) && T.IsNegativeInfinity(l4))
			return UnivariateMoments<T>.Degenerate(T.Zero);
		
		var two = Numbers<T>.Two;
		var three = Numbers<T>.Three;
		var four = Numbers<T>.Four;
		var six = Numbers<T>.Six;

		var mean = T.Exp(l1);

		var d2 = T.FusedMultiplyAdd(-two, l1, l2);
		var d3 = T.FusedMultiplyAdd(-three, l1, l3);
		var d4 = T.FusedMultiplyAdd(-four, l1, l4);

		if (!(NumericUtils.GreaterThan(d2, T.Zero)))
		{
			return new UnivariateMoments<T>(
				mean, T.NaN, T.NaN, T.NaN);
		}

		var logE2 = LogMath.LogExpM1(d2);
		var logE3 = LogMath.LogExpM1(d3);
		var logE4 = LogMath.LogExpM1(d4);

		var variance = T.Exp(two * l1 + logE2);

		var skewnessScale =
			logE2 + Fractions<T>.Half * logE2;

		var kurtosisScale = two * logE2;

		var skewness =
			T.Exp(logE3 - skewnessScale)
			- three * T.Exp(logE2 - skewnessScale);

		var excessKurtosis =
			T.Exp(logE4 - kurtosisScale)
			- four * T.Exp(logE3 - kurtosisScale)
			+ six * T.Exp(logE2 - kurtosisScale)
			- three;

		return new UnivariateMoments<T>(mean, variance, skewness, excessKurtosis);
	}

	/// <summary>
	/// Calculates moment characteristics from logarithmic factorial moments.
	/// </summary>
	[Pure]
	public static UnivariateMoments<T> FromLogFactorialMoments<T>(T f1, T f2, T f3, T f4) where T : IFloatingPointIeee754<T>
	{
		var logThree = Logs<T>.NaturalThree;
		var logSix = T.Log(Numbers<T>.Six);
		var logSeven = T.Log(Numbers<T>.Seven);

		var m1 = f1;
		var m2 = LogMath.LogAddExp(f1, f2);
		var m3 = LogMath.LogAddExp(LogMath.LogAddExp(f1, logThree + f2), f3);
		var m4 = LogMath.LogAddExp(LogMath.LogAddExp(f1, logSeven + f2), LogMath.LogAddExp(logSix + f3, f4));

		return FromLogRawMoments(m1, m2, m3, m4);
	}
}