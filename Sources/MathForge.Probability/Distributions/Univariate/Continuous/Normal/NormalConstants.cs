using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>
/// Provides constants of the standard normal distribution.
/// </summary>
public static class NormalConstants<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>
	/// The seventy-fifth percentile of the standard normal distribution.
	/// </summary>
	public static readonly T UpperQuartile = T.CreateChecked(0.67448975019608174320);

	/// <summary>
	/// The interquartile range of the standard normal distribution.
	/// </summary>
	public static readonly T InterquartileRange = Numbers<T>.Two * UpperQuartile;

	/// <summary>
	/// The median absolute deviation of the standard normal distribution.
	/// </summary>
	public static readonly T MedianAbsoluteDeviation = UpperQuartile;

	/// <summary>
	/// The differential entropy of the standard normal distribution.
	/// </summary>
	public static readonly T DifferentialEntropy = Fractions<T>.Half + Maths<T>.LnSqrtTau;
}
