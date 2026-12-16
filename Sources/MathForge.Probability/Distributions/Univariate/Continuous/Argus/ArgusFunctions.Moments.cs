using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Argus;

public sealed partial class ArgusFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Moments

	/// <summary>Calculates the mean, variance, skewness and excess kurtosis.</summary>
	[Pure]
	public UnivariateMoments<T> CalculateMoments()
		=> _moments;

	private UnivariateMoments<T> CalculateMomentsCore()
	{
		var ratioSquared = _ratio * _ratio;

		var mean = Scale * T.FusedMultiplyAdd(-ratioSquared, _meanDeficit, T.One);
		var variance = MomentMath.Variance(StandardDeviation);

		var mu3 = DeficitCentralMoment(3);
		var mu4 = DeficitCentralMoment(4);

		var skewness = MomentMath.Skewness(-mu3, _deficitVariance);
		var excessKurtosis = MomentMath.ExcessKurtosis(mu4, _deficitVariance);

		return new UnivariateMoments<T>(mean, variance, skewness, excessKurtosis);
	}

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return _moments.Mean;
		}

		var normalized = Expectation(t => IntegerPower.Calculate(NormalizedValue(t), order));

		return LogMath.Scale(normalized, T.CreateChecked(order) * _logScale);
	}

	#region Central Moments

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return _moments.Variance;
		}

		var moment = DeficitCentralMoment(order);

		if ((order & 1) != 0)
			moment = -moment;

		return MomentMath.LogScaleCentralMoment(moment, _logScale + Numbers<T>.Two * _logRatio, order);
	}

	private T DeficitCentralMoment(int order)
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
	public T StandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => T.One,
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
