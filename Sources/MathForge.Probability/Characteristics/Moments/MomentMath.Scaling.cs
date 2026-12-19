using System.Numerics;
using MathForge.Numerics.Integers;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Characteristics.Moments;

public static partial class MomentMath
{
	/// <summary>Calculates the mean after an affine transformation.</summary>
	[Pure]
	public static T AffineMean<T>(T mean, T scale, T offset) where T : IFloatingPointIeee754<T>
		=> T.FusedMultiplyAdd(mean, scale, offset);

	/// <summary>Calculates the variance after scaling.</summary>
	[Pure]
	public static T ScaleVariance<T>(T variance, T scale) where T : INumber<T>
		=> variance * scale * scale;

	/// <summary>Calculates the standard deviation after scaling.</summary>
	[Pure]
	public static T ScaleDeviation<T>(T deviation, T scale) where T : INumber<T>
		=> deviation * T.Abs(scale);

	/// <summary>Calculates skewness after scaling.</summary>
	[Pure]
	public static T ScaleSkewness<T>(T skewness, T scale) where T : IFloatingPointIeee754<T>
	{
		if (T.IsZero(scale))
			return T.NaN;

		return T.IsNegative(scale) ? -skewness : skewness;
	}

	/// <summary>Calculates a central moment after scaling.</summary>
	[Pure]
	public static T ScaleCentralMoment<T>(T moment, T scale, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (T.IsZero(scale))
			return T.Zero;

		return moment * IntegerPower.Calculate(scale, order);
	}

	/// <summary>
	/// Calculates a central moment using a logarithmic scale magnitude.
	/// </summary>
	[Pure]
	public static T LogScaleCentralMoment<T>(T moment, T logScale, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);
		return order == 0 ? T.One : LogMath.Scale(moment, T.CreateChecked(order) * logScale);
	}

	/// <summary>
	/// Scales a logarithmic moment by a logarithmic scale magnitude.
	/// </summary>
	[Pure]
	public static T ScaleLogMoment<T>(T logMoment, T logScale, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);
		return order == 0 ? logMoment : T.FusedMultiplyAdd(T.CreateChecked(order), logScale, logMoment);
	}

	/// <summary>Calculates a cumulant after scaling.</summary>
	[Pure]
	public static T ScaleCumulant<T>(T cumulant, T scale, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);
		return ScaleCentralMoment(cumulant, scale, order);
	}

	/// <summary>Calculates moment characteristics after an affine transformation.</summary>
	[Pure]
	public static UnivariateMoments<T> AffineTransform<T>(UnivariateMoments<T> moments, T scale, T offset) where T : IFloatingPointIeee754<T>
	{
		if (T.IsZero(scale))
			return UnivariateMoments<T>.Degenerate(offset);

		return new UnivariateMoments<T>(
			AffineMean(moments.Mean, scale, offset),
			ScaleVariance(moments.Variance, scale),
			ScaleSkewness(moments.Skewness, scale),
			moments.ExcessKurtosis);
	}

	/// <summary>Calculates a weighted integer power.</summary>
	[Pure]
	public static T WeightedPower<T>(T weight, T value, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return weight;
			case 1: return weight * value;
		}

		if (T.IsNaN(weight) || T.IsNaN(value))
			return T.NaN;

		if (T.IsZero(weight) || T.IsZero(value))
			return T.Zero;

		var result = LogMath.Scale(weight, T.CreateChecked(order) * T.Log(T.Abs(value)));

		return T.IsNegative(value) && (order & 1) != 0
			? -result
			: result;
	}
}