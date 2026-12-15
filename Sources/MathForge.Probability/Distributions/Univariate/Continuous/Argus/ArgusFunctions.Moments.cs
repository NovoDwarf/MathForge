using MathForge.Characteristics.Moments;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Argus;

public sealed partial class ArgusFunctions
{
	#region Moments

	/// <summary>Calculates the mean, variance, skewness and excess kurtosis.</summary>
	[Pure]
	public UnivariateMoments<double> CalculateMoments()
		=> _moments;

	private UnivariateMoments<double> CalculateMomentsCore()
	{
		var ratioSquared = _ratio * _ratio;

		var mean = Scale * Math.FusedMultiplyAdd(-ratioSquared, _meanDeficit, 1.0);
		var variance = MomentMath.Variance(StandardDeviation);

		var mu3 = DeficitCentralMoment(3);
		var mu4 = DeficitCentralMoment(4);

		var skewness = MomentMath.Skewness(-mu3, _deficitVariance);
		var excessKurtosis = MomentMath.ExcessKurtosis(mu4, _deficitVariance);

		return new UnivariateMoments<double>(mean, variance, skewness, excessKurtosis);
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
			case 1: return _moments.Mean;
		}

		var normalized = Expectation(t => IntegerPower.Calculate(NormalizedValue(t), order));

		return LogMath.Scale(normalized, order * _logScale);
	}

	#region Central Moments

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public double CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return 1.0;
			case 1: return 0.0;
			case 2: return _moments.Variance;
		}

		var moment = DeficitCentralMoment(order);

		if ((order & 1) != 0)
			moment = -moment;

		return MomentMath.LogScaleCentralMoment(moment, _logScale + 2.0 * _logRatio, order);
	}

	private double DeficitCentralMoment(int order)
	{
		return Expectation(t =>
		{
			var deficit = NormalizedDeficit(t) - _meanDeficit;
			return IntegerPower.Calculate(deficit, order);
		});
	}

	#endregion

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public double StandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => 1.0,
			1 => 0.0,
			2 => 1.0,
			3 => _moments.Skewness,
			4 => MomentMath.FromExcessKurtosis(_moments.Kurtosis),
			_ => Expectation(t =>
			{
				var z = MomentMath.Standardize(_meanDeficit, NormalizedDeficit(t), _deficitDeviation);
				return IntegerPower.Calculate(z, order);
			})
		};
	}
}
