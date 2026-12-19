using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Characteristics.Moments;

/// <summary>
/// Provides mathematical operations and transformations
/// for statistical moments.
/// </summary>
public static partial class MomentMath
{
	/// <summary>Calculates the standard deviation from the variance.</summary>
	[Pure]
	public static T StandardDeviation<T>(T variance) where T : IFloatingPointIeee754<T> 
		=> T.Sqrt(variance);

	/// <summary>Calculates the variance from the standard deviation.</summary>
	[Pure]
	public static T Variance<T>(T deviation) where T : INumber<T>
		=> deviation * deviation;

	/// <summary>Calculates skewness from the third central moment.</summary>
	[Pure]
	public static T Skewness<T>(T thirdMoment, T variance) where T : IFloatingPointIeee754<T>
		=> (thirdMoment / variance) / T.Sqrt(variance);

	/// <summary>Calculates kurtosis from the fourth central moment.</summary>
	[Pure]
	public static T Kurtosis<T>(T fourthMoment, T variance) where T : IFloatingPoint<T>
		=> (fourthMoment / variance) / variance;

	/// <summary>Calculates excess kurtosis from the fourth central moment.</summary>
	[Pure]
	public static T ExcessKurtosis<T>(T fourthMoment, T variance) where T : IFloatingPoint<T>
		=> ToExcessKurtosis(Kurtosis(fourthMoment, variance));

	/// <summary>Converts kurtosis to excess kurtosis.</summary>
	[Pure]
	public static T ToExcessKurtosis<T>(T kurtosis) where T : INumber<T>
		=> kurtosis - Numbers<T>.Three;

	/// <summary>Converts excess kurtosis to kurtosis.</summary>
	[Pure]
	public static T FromExcessKurtosis<T>(T excessKurtosis) where T : INumber<T>
		=> excessKurtosis + Numbers<T>.Three;
}