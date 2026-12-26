using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Weibull;

/// <summary>
/// Provides probability, reliability and moment functions
/// for the Weibull distribution.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
public sealed partial class WeibullFunctions<T> where T : IFloatingPointIeee754<T>
{
	private readonly T _logShape;
	private readonly T _logScale;
	private readonly T _logStandardMean;
	private readonly T _logStandardVariance;

	/// <summary>
	/// Initializes the Weibull distribution functions.
	/// </summary>
	public WeibullFunctions(T shape, T scale)
	{
		MathGuard.ThrowIfNotFinite(shape);
		MathGuard.ThrowIfNegativeOrZero(shape);

		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		Shape = shape;
		Scale = scale;

		_logShape = T.Log(shape);
		_logScale = T.Log(scale);

		var (logMean, logVariance, skewness, excessKurtosis) = CalculateStandardMoments(shape);

		_logStandardMean = logMean;
		_logStandardVariance = logVariance;

		LogMean = logMean + _logScale;
		LogStandardDeviation = T.FusedMultiplyAdd(Fractions<T>.Half, logVariance, _logScale);
		LogVariance = Numbers<T>.Two * LogStandardDeviation;
		StandardDeviation = IsExponential ? Scale : T.Exp(LogStandardDeviation);
		Moments = new UnivariateMoments<T>(
			Mean: IsExponential ? Scale : T.Exp(LogMean),
			Variance: IsExponential ? Scale * Scale : T.Exp(LogVariance),
			Skewness: skewness,
			ExcessKurtosis: excessKurtosis);
	}

	/// <summary>Gets the shape parameter.</summary>
	public T Shape { get; }

	/// <summary>Gets the scale parameter.</summary>
	public T Scale { get; }

	#region Classification

	/// <summary>Indicates whether the distribution is exponential.</summary>
	public bool IsExponential => NumericUtils.AreEqual(Shape, T.One);

	/// <summary>Indicates whether the scale parameter equals one.</summary>
	public bool IsStandard => NumericUtils.AreEqual(Scale, T.One);

	/// <summary>Indicates whether the distribution is standard exponential.</summary>
	public bool IsStandardExponential => IsExponential && IsStandard;

	/// <summary>Indicates whether the distribution is Rayleigh.</summary>
	public bool IsRayleigh => NumericUtils.AreEqual(Shape, Numbers<T>.Two);

	#endregion

	#region Support

	/// <summary>Gets the lower support boundary.</summary>
	public T Minimum => T.Zero;

	/// <summary>Gets the upper support boundary.</summary>
	public T Maximum => T.PositiveInfinity;

	#endregion

	#region Characteristics

	/// <summary>Gets the arithmetic mean.</summary>
	public T Mean => Moments.Mean;

	/// <summary>Gets the median.</summary>
	public T Median => TransformExponential(Logs<T>.NaturalTwo);

	/// <summary>Gets the mode.</summary>
	public T Mode => NumericUtils.LessThanOrEqual(Shape, T.One) ? T.Zero : ScaleByExponent(T.LogP1(-T.One / Shape) / Shape);

	/// <summary>Gets the variance.</summary>
	public T Variance => Moments.Variance;

	/// <summary>Gets the standard deviation.</summary>
	public T StandardDeviation { get; }

	/// <summary>Gets the skewness.</summary>
	public T Skewness => Moments.Skewness;

	/// <summary>Gets the kurtosis.</summary>
	public T Kurtosis => Moments.Kurtosis;

	/// <summary>Gets the excess kurtosis.</summary>
	public T ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>Gets the logarithmic mean.</summary>
	public T LogMean { get; }

	/// <summary>Gets the logarithmic variance.</summary>
	public T LogVariance { get; }

	/// <summary>Gets the logarithmic standard deviation.</summary>
	public T LogStandardDeviation { get; }

	/// <summary>Gets the differential entropy.</summary>
	public T DifferentialEntropy => T.FusedMultiplyAdd(
		Maths<T>.EulerMascheroni,
		T.One - T.One / Shape,
		T.One + _logScale - _logShape);

	/// <summary>Gets the univariate moment characteristics.</summary>
	public UnivariateMoments<T> Moments { get; }

	#endregion

	#region Transformations

	/// <summary>
	/// Transforms a standard exponential variate
	/// into a Weibull variate.
	/// </summary>
	[Pure]
	internal T TransformExponential(T value)
		=> TransformExponential(value, Shape, Scale, _logScale);

	/// <summary>
	/// Transforms a standard exponential variate
	/// into a Weibull variate.
	/// </summary>
	[Pure]
	internal static T TransformExponential(T value, T shape, T scale, T logScale)
	{
		if (T.IsNaN(value) || NumericUtils.LessThan(value, T.Zero))
			return T.NaN;

		if (T.IsZero(value))
			return T.Zero;

		if (NumericUtils.AreEqual(shape, T.One))
			return scale * value;

		var exponent = T.Log(value) / shape;
		var factor = T.Exp(exponent);

		return T.IsNormal(factor)
			? scale * factor
			: T.Exp(logScale + exponent);
	}

	#endregion

	#region Numerical Helpers

	/// <summary>Calculates the logarithmic scale ratio.</summary>
	[Pure]
	private T CalculateLogScaleRatio(T x)
		=> LogMath.LogRatio(x, Scale);

	/// <summary>Scales the exponential of an argument.</summary>
	[Pure]
	private T ScaleByExponent(T exponent)
	{
		var factor = T.Exp(exponent);

		return T.IsNormal(factor)
			? Scale * factor
			: T.Exp(_logScale + exponent);
	}

	#endregion

	private static class Constants
	{
		public static readonly T ZetaTwo = T.CreateChecked(1.64493406684822643647);

		public static readonly T ZetaThree = T.CreateChecked(1.20205690315959428540);

		public static readonly T LogZetaTwo = T.Log(ZetaTwo);

		public static readonly T LimitSkewness = -Numbers<T>.Two * ZetaThree / (ZetaTwo * T.Sqrt(ZetaTwo));

		public static readonly T LimitExcessKurtosis = T.CreateChecked(2.4);

		public static readonly T LargeShapeThreshold = T.CreateChecked(100);

		public static readonly T SmallHazardThreshold = Floats<T>.SqrtMachineEpsilon;

		public static readonly T TwentyFour = Numbers<T>.Four * Numbers<T>.Six;
	}
}
