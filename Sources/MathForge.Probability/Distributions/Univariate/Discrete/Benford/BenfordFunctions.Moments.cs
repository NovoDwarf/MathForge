using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

public static partial class BenfordFunctions<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	#region Moments

	/// <summary>Calculates the mean, variance, skewness and excess kurtosis.</summary>
	[Pure]
	public static UnivariateMoments<TReal> CalculateMoments(int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (radix == 2)
			return new UnivariateMoments<TReal>(
				Mean: TReal.One,
				Variance: TReal.Zero,
				Skewness: TReal.NaN,
				ExcessKurtosis: TReal.NaN);

		var logRadix = TReal.Log(TReal.CreateChecked(radix));

		var mean = new CompensatedSum<TReal>();

		for (var k = 1; k < radix; k++)
		{
			var probability = TReal.LogP1(TReal.One / TReal.CreateChecked(k)) / logRadix;
			mean.Add(TReal.CreateChecked(k) * probability);
		}

		var mu = mean.Value;

		var second = new CompensatedSum<TReal>();
		var third = new CompensatedSum<TReal>();
		var fourth = new CompensatedSum<TReal>();

		for (var k = 1; k < radix; k++)
		{
			var probability = TReal.LogP1(TReal.One / TReal.CreateChecked(k)) / logRadix;
			var delta = TReal.CreateChecked(k) - mu;
			var square = delta * delta;

			second.Add(square * probability);
			third.Add(square * delta * probability);
			fourth.Add(square * square * probability);
		}

		var variance = second.Value;
		var sigma = TReal.Sqrt(variance);

		return new UnivariateMoments<TReal>(
			Mean: mu,
			Variance: variance,
			Skewness: third.Value / (variance * sigma),
			ExcessKurtosis: fourth.Value / (variance * variance) - Numbers<TReal>.Three);
	}

	private static (TReal Sign, TReal LogMagnitude) CalculateLogCenteredMoment(int radix, int order, TReal mean, TReal scale)
	{
		var logLogRadix = TReal.Log(TReal.Log(TReal.CreateChecked(radix)));
		var logScale = TReal.Log(scale);

		var positive = TReal.NegativeInfinity;
		var negative = TReal.NegativeInfinity;

		var isOdd = (order & 1) != 0;

		for (var k = 1; k < radix; k++)
		{
			var delta = TReal.CreateChecked(k) - mean;

			if (delta == TReal.Zero)
				continue;

			var logAbsolute =
				TReal.Log(TReal.Abs(delta)) - logScale;

			var term = LogProbabilityMassCore(k, logLogRadix) + TReal.CreateChecked(order) * logAbsolute;

			if (isOdd && delta < TReal.Zero)
				negative = LogMath.LogAddExp(negative, term);
			else
				positive = LogMath.LogAddExp(positive, term);
		}

		return EvaluateLogSignedDifference(positive, negative);
	}

	private static TReal ScaleMoment(TReal moment, TReal logScale) 
		=> moment == TReal.Zero 
			? moment 
			: TReal.CopySign(TReal.Exp(TReal.Log(TReal.Abs(moment)) + logScale), moment);

	#endregion

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public static TReal RawMoment(int radix, int order)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0 || radix == 2)
			return TReal.One;

		// For low orders, direct compensated summation
		// is both efficient and sufficiently stable.

		if (order > 16)
			return TReal.Exp(LogRawMoment(radix, order));

		var logRadix = TReal.Log(TReal.CreateChecked(radix));
		var sum = new CompensatedSum<TReal>();

		for (var k = 1; k < radix; k++)
		{
			var probability = TReal.LogP1(TReal.One / TReal.CreateChecked(k)) / logRadix;
			var term = IntegerPower.Calculate(TReal.CreateChecked(k), order) * probability;

			sum.Add(term);
		}

		return sum.Value;

	}

	/// <summary>Calculates the natural logarithm of the raw moment.</summary>
	[Pure]
	public static TReal LogRawMoment(int radix, int order)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0 || radix == 2)
			return TReal.Zero;

		var maximum = TReal.CreateChecked(radix) - TReal.One;
		var logMaximum = TReal.Log(maximum);
		var logLogRadix = TReal.Log(TReal.Log(TReal.CreateChecked(radix)));

		var result = TReal.NegativeInfinity;

		for (var k = 1; k < radix; k++)
		{
			var term = LogProbabilityMassCore(k, logLogRadix) + TReal.CreateChecked(order) * TReal.Log(TReal.CreateChecked(k) / maximum);
			result = LogMath.LogAddExp(result, term);
		}

		return result + TReal.CreateChecked(order) * logMaximum;
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public static TReal CentralMoment(int radix, int order)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return TReal.One;

		if (order == 1 || radix == 2)
			return TReal.Zero;

		return CentralMoment(radix, order, CalculateMoments(radix));
	}

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public static TReal CentralMoment(int radix, int order, UnivariateMoments<TReal> moments)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return TReal.One;

		if (order == 1 || radix == 2)
			return TReal.Zero;

		var logStandardDeviation = Fractions<TReal>.Half * TReal.Log(moments.Variance);

		switch (order)
		{
			case 2: return moments.Variance;
			case 3: return ScaleMoment(moments.Skewness, Numbers<TReal>.Three * logStandardDeviation);
			case 4: return ScaleMoment(moments.Kurtosis, Numbers<TReal>.Four * logStandardDeviation);
		}

		var scale = TReal.CreateChecked(radix) - TReal.One;

		var (sign, logMagnitude) = CalculateLogCenteredMoment(radix, order, moments.Mean, scale);

		if (sign == TReal.Zero)
			return TReal.Zero;

		return sign * TReal.Exp(logMagnitude + TReal.CreateChecked(order) * TReal.Log(scale));
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public static TReal StandardizedMoment(int radix, int order)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return TReal.One;

		if (radix == 2)
			return TReal.NaN;

		if (order == 1)
			return TReal.Zero;

		if (order == 2)
			return TReal.One;

		return StandardizedMoment(radix, order, CalculateMoments(radix));
	}

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public static TReal StandardizedMoment(int radix, int order, UnivariateMoments<TReal> moments)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return TReal.One;

		if (radix == 2)
			return TReal.NaN;

		switch (order)
		{
			case 1: return TReal.Zero;
			case 2: return TReal.One;
			case 3: return moments.Skewness;
			case 4: return moments.Kurtosis;
		}

		var standardDeviation = TReal.Sqrt(moments.Variance);

		var (sign, logMagnitude) = CalculateLogCenteredMoment(radix, order, moments.Mean, standardDeviation);

		if (sign == TReal.Zero)
			return TReal.Zero;

		return sign * TReal.Exp(logMagnitude);
	}

	#endregion

	#region Factorial Moments

	/// <summary>Calculates the falling factorial moment of the specified order.</summary>
	[Pure]
	public static TReal FactorialMoment(int radix, int order)
		=> TReal.Exp(LogFactorialMoment(radix, order));

	/// <summary>Calculates the natural logarithm of the factorial moment.</summary>
	[Pure]
	public static TReal LogFactorialMoment(int radix, int order)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return TReal.Zero;

		if (order >= radix)
			return TReal.NegativeInfinity;

		if (order == 1)
			return LogRawMoment(radix, 1);

		var logLogRadix = TReal.Log(TReal.Log(TReal.CreateChecked(radix)));

		// (r)_r = r!
		// (k+1)_r / (k)_r = (k+1)/(k+1-r).

		var logFactorial = LogGammaFunction.Calculate(TReal.CreateChecked(order) + TReal.One);
		var result = TReal.NegativeInfinity;

		for (var k = order; k < radix; k++)
		{
			var term = LogProbabilityMassCore(k, logLogRadix) + logFactorial;

			result = LogMath.LogAddExp(result, term);

			if (k < radix - 1)
				logFactorial += TReal.LogP1(TReal.CreateChecked(order) / (TReal.CreateChecked(k) + TReal.One - TReal.CreateChecked(order)));
		}

		return result;
	}

	#endregion

	#region Cumulants

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public static TReal Cumulant(int radix, int order)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegativeOrZero(order);

		if (radix == 2)
			return order == 1 ? TReal.One : TReal.Zero;

		return Cumulant(radix, order, CalculateMoments(radix));
	}

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public static TReal Cumulant(int radix, int order, UnivariateMoments<TReal> moments)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegativeOrZero(order);

		if (order == 1)
			return moments.Mean;

		if (radix == 2)
			return TReal.Zero;

		var logStandardDeviation = Fractions<TReal>.Half * TReal.Log(moments.Variance);

		switch (order)
		{
			case 2: return moments.Variance;
			case 3: return ScaleMoment(moments.Skewness, Numbers<TReal>.Three * logStandardDeviation);
			case 4: return ScaleMoment(moments.ExcessKurtosis, Numbers<TReal>.Four * logStandardDeviation);
		}

		// Calculate cumulants of the standardized variable,
		// then restore the original scale.

		var length = checked(order + 1);

		var standardizedMoments = new TReal[length];
		var cumulants = new TReal[length];

		standardizedMoments[0] = TReal.One;
		standardizedMoments[1] = TReal.Zero;
		standardizedMoments[2] = TReal.One;
		standardizedMoments[3] = moments.Skewness;
		standardizedMoments[4] = moments.Kurtosis;

		cumulants[1] = TReal.Zero;
		cumulants[2] = TReal.One;
		cumulants[3] = moments.Skewness;
		cumulants[4] = moments.ExcessKurtosis;

		for (var r = 5; r <= order; r++)
		{
			standardizedMoments[r] = StandardizedMoment(radix, r, moments);

			var sum = new CompensatedSum<TReal>();

			sum.Add(standardizedMoments[r]);

			var coefficient = TReal.CreateChecked(r) - TReal.One;

			for (var k = 2; k <= r - 2; k++)
			{
				sum.Add(-coefficient * cumulants[k] * standardizedMoments[r - k]);
				coefficient *= TReal.CreateChecked(r - k) / TReal.CreateChecked(k);
			}

			cumulants[r] = sum.Value;
		}

		return ScaleMoment(cumulants[order], TReal.CreateChecked(order) * logStandardDeviation);
	}

	#endregion
}
