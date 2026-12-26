using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>
/// Provides probability, reliability and moment functions
/// for the truncated standard normal distribution.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
public sealed partial class StandardTruncatedNormalFunctions<T>
	where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	private readonly T _logLowerDensity;
	private readonly T _logUpperDensity;
	private readonly T _logStandardDeviation;
	
	/// <summary>
	/// Initializes the truncated standard normal distribution functions.
	/// </summary>
	/// <param name="minimum">The lower truncation boundary.</param>
	/// <param name="maximum">The upper truncation boundary.</param>
	public StandardTruncatedNormalFunctions(T minimum, T maximum)
	{
		MathGuard.ThrowIfIsNaN(minimum);
		MathGuard.ThrowIfIsNaN(maximum);
		MathGuard.ThrowIfLessThanOrEqual(maximum, minimum);

		Minimum = minimum;
		Maximum = maximum;

		LogNormalization = StandardNormalFunctions.LogIntervalProbability(minimum, maximum);

		MathGuard.ThrowIfNotFinite(LogNormalization, MathGuardExceptionKind.Arithmetic, null, "Unable to evaluate truncation probability.");

		_logLowerDensity = T.IsFinite(minimum) ? StandardNormalFunctions.LogProbabilityDensity(minimum) - LogNormalization : T.NegativeInfinity;
		_logUpperDensity = T.IsFinite(maximum) ? StandardNormalFunctions.LogProbabilityDensity(maximum) - LogNormalization : T.NegativeInfinity;

		Moments = CalculateMoments();

		StandardDeviation = T.Sqrt(Moments.Variance);
		_logStandardDeviation = T.Log(StandardDeviation);
	}

	/// <summary>Gets the logarithmic normalization factor.</summary>
	public T LogNormalization { get; }

	#region Classification

	/// <summary>Indicates whether the lower boundary is finite.</summary>
	public bool IsLowerBounded => T.IsFinite(Minimum);

	/// <summary>Indicates whether the upper boundary is finite.</summary>
	public bool IsUpperBounded => T.IsFinite(Maximum);

	/// <summary>Indicates whether both boundaries are finite.</summary>
	public bool IsBounded => IsLowerBounded && IsUpperBounded;

	/// <summary>Indicates whether the distribution is untruncated.</summary>
	public bool IsUntruncated => !IsLowerBounded && !IsUpperBounded;

	/// <summary>Indicates whether the distribution is symmetric.</summary>
	public bool IsSymmetric => NumericUtils.AreEqual(Minimum, -Maximum);

	#endregion

	#region Support

	/// <summary>Gets the lower truncation boundary.</summary>
	public T Minimum { get; }

	/// <summary>Gets the upper truncation boundary.</summary>
	public T Maximum { get; }

	#endregion

	#region Characteristics

	/// <summary>Gets the normalization factor.</summary>
	public T Normalization => T.Exp(LogNormalization);

	/// <summary>Gets the arithmetic mean.</summary>
	public T Mean => Moments.Mean;

	/// <summary>Gets the median.</summary>
	public T Median => IsSymmetric ? T.Zero : Quantile(Fractions<T>.Half);

	/// <summary>Gets the mode.</summary>
	public T Mode => T.Clamp(T.Zero, Minimum, Maximum);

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

	/// <summary>Gets the univariate moment characteristics.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>Gets the differential entropy.</summary>
	public T DifferentialEntropy => IsUntruncated
		? NormalConstants<T>.DifferentialEntropy
		: T.FusedMultiplyAdd(Fractions<T>.Half, RawMoment(2), LogNormalization + Maths<T>.LnSqrtTau);

	#endregion

	internal static class Constants
	{
		public static readonly T TwentyFour = Numbers<T>.Four * Numbers<T>.Six;

		public static readonly T GeneratingFunctionThreshold = T.CreateChecked(1e-4);
	}
}
