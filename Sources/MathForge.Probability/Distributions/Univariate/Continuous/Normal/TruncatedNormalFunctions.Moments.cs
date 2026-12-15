using MathForge.Characteristics.Moments;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

public sealed partial class TruncatedNormalFunctions
{
	#region Moments

	private UnivariateMoments<double> CalculateMoments()
	{
		var mean = IsSymmetric
			? Location
			: Math.Clamp(Destandardize(StandardMoments.Mean), Minimum, Maximum);

		var variance = StandardDeviation * StandardDeviation;
		var skewness = IsSymmetric
			? 0.0
			: StandardMoments.Skewness;

		return new(mean, variance, skewness, StandardMoments.ExcessKurtosis);
	}

	private static double ScaleMoment(double moment, double logScale)
	{
		if (moment == 0.0)
			return moment;

		return Math.CopySign(Math.Exp(Math.Log(Math.Abs(moment)) + logScale), moment);
	}

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public double RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return 1.0;
			case 1: return Mean;
		}

		if (IsUntruncated)
			return NormalMomentFunctions.RawMoment(Location, Scale, order);

		if (IsStandard)
			return _functions.RawMoment(order);

		if (Mean == 0.0)
			return CentralMoment(order);

		var scale = Math.Max(Math.Abs(Mean), StandardDeviation);

		var normalizedMean = Mean / scale;
		var normalizedDeviation = StandardDeviation / scale;

		var result = 0.0;
		var coefficient = 1.0;

		for (long k = 0; k <= order; k++)
		{
			var moment = k switch
			{
				0 => 1.0,
				1 => 0.0,
				_ => StandardizedMoment((int)k)
			};

			if (moment != 0.0)
			{
				result += coefficient
						  * IntegerPower.Calculate(normalizedMean, order - (int)k)
						  * IntegerPower.Calculate(normalizedDeviation, (int)k)
						  * moment;
			}

			coefficient *= (order - (double)k) / (k + 1.0);
		}

		return ScaleMoment(result, order * Math.Log(scale));
	}

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public double CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return 1.0;
			case 1: return 0.0;
			case 2: return Moments.Variance;
		}

		if (IsUntruncated)
			return NormalMomentFunctions.CentralMoment(Scale, order);

		if (IsSymmetric && (order & 1) != 0)
			return 0.0;

		return ScaleMoment(_functions.StandardizedMoment(order), order * Math.Log(StandardDeviation));
	}

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public double StandardizedMoment(int order)
		=> _functions.StandardizedMoment(order);

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public double Cumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		switch (order)
		{
			case 1: return Mean;
			case 2: return Moments.Variance;
		}

		if (IsUntruncated)
			return 0.0;

		return ScaleMoment(_functions.Cumulant(order), order * _logScale);
	}

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public double MomentGeneratingFunction(double t) 
		=> Math.Exp(LogMomentGeneratingFunction(t));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public double LogMomentGeneratingFunction(double t)
	{
		switch (t)
		{
			case double.NaN: return double.NaN;
			case 0.0: return 0.0;
		}

		if (IsUntruncated)
			return NormalMomentFunctions.LogMomentGeneratingFunction(Location, Scale, t);

		if (double.IsPositiveInfinity(t))
			return Maximum > 0.0 ? double.PositiveInfinity : double.NegativeInfinity;
		
		if (double.IsNegativeInfinity(t))
			return Minimum < 0.0 ? double.PositiveInfinity : double.NegativeInfinity;
		
		var scaled = t * StandardDeviation;

		if (!(Math.Abs(scaled) < 1e-4))
			return t * Location + _functions.LogMomentGeneratingFunction(t * Scale);

		var squared = scaled * scaled;

		return t * Mean
			   + squared * 0.5
			   + Moments.Skewness * squared * scaled / 6.0
			   + Moments.ExcessKurtosis * squared * squared / 24.0;
	}

	#endregion
}
