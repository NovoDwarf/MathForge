using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

public static partial class BenfordFunctions
{
	#region Moments

	/// <summary>Calculates the mean, variance, skewness and excess kurtosis.</summary>
	[Pure]
	public static UnivariateMoments<double> CalculateMoments(int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (radix == 2)
		{
			return new UnivariateMoments<double>(
				Mean: 1.0,
				Variance: 0.0,
				Skewness: double.NaN,
				ExcessKurtosis: double.NaN);
		}

		var logRadix = Math.Log(radix);

		var mean = new CompensatedSum<double>();

		for (var k = 1; k < radix; k++)
		{
			var probability =
				double.LogP1(1.0 / k) / logRadix;

			mean.Add(k * probability);
		}

		var mu = mean.Value;

		var second = new CompensatedSum<double>();
		var third = new CompensatedSum<double>();
		var fourth = new CompensatedSum<double>();

		for (var k = 1; k < radix; k++)
		{
			var probability = double.LogP1(1.0 / k) / logRadix;

			var delta = k - mu;
			var square = delta * delta;

			second.Add(square * probability);
			third.Add(square * delta * probability);
			fourth.Add(square * square * probability);
		}

		var variance = second.Value;
		var sigma = Math.Sqrt(variance);

		return new UnivariateMoments<double>(
			Mean: mu,
			Variance: variance,
			Skewness: third.Value / (variance * sigma),
			ExcessKurtosis: fourth.Value / (variance * variance) - 3.0);
	}

	private static (double Sign, double LogMagnitude) CalculateLogCenteredMoment(int radix, int order, double mean, double scale)
	{
		var logLogRadix = Math.Log(Math.Log(radix));
		var logScale = Math.Log(scale);

		var positive = double.NegativeInfinity;
		var negative = double.NegativeInfinity;

		var isOdd = (order & 1) != 0;

		for (var k = 1; k < radix; k++)
		{
			var delta = k - mean;

			if (delta == 0.0)
				continue;

			var logAbsolute =
				Math.Log(Math.Abs(delta)) - logScale;

			var term =
				LogProbabilityMassCore(k, logLogRadix)
				+ order * logAbsolute;

			if (isOdd && delta < 0.0)
				negative = LogMath.LogAddExp(negative, term);
			else
				positive = LogMath.LogAddExp(positive, term);
		}

		return EvaluateLogSignedDifference(positive, negative);
	}

	private static double ScaleMoment(double moment, double logScale)
	{
		if (moment == 0.0)
			return moment;

		return Math.CopySign(Math.Exp(Math.Log(Math.Abs(moment)) + logScale), moment);
	}

	#endregion

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public static double RawMoment(int radix, int order)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0 || radix == 2)
			return 1.0;

		// For low orders, direct compensated summation
		// is both efficient and sufficiently stable.

		if (order > 16)
			return Math.Exp(LogRawMoment(radix, order));

		var logRadix = Math.Log(radix);
		var sum = new CompensatedSum<double>();

		for (var k = 1; k < radix; k++)
		{
			var probability = double.LogP1(1.0 / k) / logRadix;
			var term = IntegerPower.Calculate((double)k, order) * probability;

			sum.Add(term);
		}

		return sum.Value;

	}

	/// <summary>Calculates the natural logarithm of the raw moment.</summary>
	[Pure]
	public static double LogRawMoment(int radix, int order)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0 || radix == 2)
			return 0.0;

		var maximum = radix - 1.0;
		var logMaximum = Math.Log(maximum);
		var logLogRadix = Math.Log(Math.Log(radix));

		var result = double.NegativeInfinity;

		for (var k = 1; k < radix; k++)
		{
			var term = LogProbabilityMassCore(k, logLogRadix) + order * Math.Log(k / maximum);
			result = LogMath.LogAddExp(result, term);
		}

		return result + order * logMaximum;
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public static double CentralMoment(int radix, int order)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return 1.0;

		if (order == 1 || radix == 2)
			return 0.0;

		return CentralMoment(radix, order, CalculateMoments(radix));
	}

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public static double CentralMoment(int radix, int order, UnivariateMoments<double> moments)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return 1.0;

		if (order == 1 || radix == 2)
			return 0.0;

		var logStandardDeviation = 0.5 * Math.Log(moments.Variance);

		switch (order)
		{
			case 2: return moments.Variance;
			case 3: return ScaleMoment(moments.Skewness, 3.0 * logStandardDeviation);
			case 4: return ScaleMoment(moments.Kurtosis, 4.0 * logStandardDeviation);
		}

		var scale = radix - 1.0;

		var (sign, logMagnitude) = CalculateLogCenteredMoment(radix, order, moments.Mean, scale);

		if (sign == 0.0)
			return 0.0;

		return sign * Math.Exp(logMagnitude + order * Math.Log(scale));
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public static double StandardizedMoment(int radix, int order)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return 1.0;

		if (radix == 2)
			return double.NaN;

		if (order == 1)
			return 0.0;

		if (order == 2)
			return 1.0;

		return StandardizedMoment(radix, order, CalculateMoments(radix));
	}

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public static double StandardizedMoment(int radix, int order, UnivariateMoments<double> moments)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return 1.0;

		if (radix == 2)
			return double.NaN;

		switch (order)
		{
			case 1: return 0.0;
			case 2: return 1.0;
			case 3: return moments.Skewness;
			case 4: return moments.Kurtosis;
		}

		var standardDeviation = Math.Sqrt(moments.Variance);

		var (sign, logMagnitude) = CalculateLogCenteredMoment(radix, order, moments.Mean, standardDeviation);

		if (sign == 0.0)
			return 0.0;

		return sign * Math.Exp(logMagnitude);
	}

	#endregion

	#region Factorial Moments

	/// <summary>Calculates the falling factorial moment of the specified order.</summary>
	[Pure]
	public static double FactorialMoment(int radix, int order)
		=> Math.Exp(LogFactorialMoment(radix, order));

	/// <summary>Calculates the natural logarithm of the factorial moment.</summary>
	[Pure]
	public static double LogFactorialMoment(int radix, int order)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return 0.0;

		if (order >= radix)
			return double.NegativeInfinity;

		if (order == 1)
			return LogRawMoment(radix, 1);

		var logLogRadix = Math.Log(Math.Log(radix));

		// (r)_r = r!
		//
		// (k+1)_r / (k)_r = (k+1)/(k+1-r).

		var logFactorial = LogGammaFunction.Calculate(order + 1.0);
		var result = double.NegativeInfinity;

		for (var k = order; k < radix; k++)
		{
			var term = LogProbabilityMassCore(k, logLogRadix) + logFactorial;

			result = LogMath.LogAddExp(result, term);

			if (k < radix - 1) 
				logFactorial += double.LogP1(order / (k + 1.0 - order));
		}

		return result;
	}

	#endregion

	#region Cumulants

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public static double Cumulant(int radix, int order)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegativeOrZero(order);

		if (radix == 2)
			return order == 1 ? 1.0 : 0.0;

		return Cumulant(radix, order, CalculateMoments(radix));
	}

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public static double Cumulant(int radix, int order, UnivariateMoments<double> moments)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);
		MathArgumentException.ThrowIfNegativeOrZero(order);

		if (order == 1)
			return moments.Mean;

		if (radix == 2)
			return 0.0;

		var logStandardDeviation = 0.5 * Math.Log(moments.Variance);

		switch (order)
		{
			case 2: return moments.Variance;
			case 3: return ScaleMoment(moments.Skewness, 3.0 * logStandardDeviation);
			case 4: return ScaleMoment(moments.ExcessKurtosis, 4.0 * logStandardDeviation);
		}

		// Calculate cumulants of the standardized variable,
		// then restore the original scale.

		var length = checked(order + 1);

		var standardizedMoments = new double[length];
		var cumulants = new double[length];

		standardizedMoments[0] = 1.0;
		standardizedMoments[1] = 0.0;
		standardizedMoments[2] = 1.0;
		standardizedMoments[3] = moments.Skewness;
		standardizedMoments[4] = moments.Kurtosis;

		cumulants[1] = 0.0;
		cumulants[2] = 1.0;
		cumulants[3] = moments.Skewness;
		cumulants[4] = moments.ExcessKurtosis;

		for (var r = 5; r <= order; r++)
		{
			standardizedMoments[r] =
				StandardizedMoment(radix, r, moments);

			var sum = new CompensatedSum<double>();

			sum.Add(standardizedMoments[r]);

			var coefficient = r - 1.0;

			for (var k = 2; k <= r - 2; k++)
			{
				sum.Add(-coefficient * cumulants[k] * standardizedMoments[r - k]);

				coefficient *= (r - k) / (double)k;
			}

			cumulants[r] = sum.Value;
		}

		return ScaleMoment(cumulants[order], order * logStandardDeviation);
	}

	#endregion
}
