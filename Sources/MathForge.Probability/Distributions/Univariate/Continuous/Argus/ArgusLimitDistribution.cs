using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Argus;

/// <summary>Represents the limiting ARGUS law at zero shape.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class ArgusLimitDistribution<T> : ContinuousDistribution<T>,
	IUnivariateMoments<T>,
	IRawMoments<T>,
	ICentralMoments<T>,
	IStandardizedMoments<T>,
	IIntervalSupport<T>,
	IMode<T>,
	IHazardFunction<T>,
	IDifferentialEntropy<T>
	where T : IFloatingPointIeee754<T>
{
	private static readonly T Two = Numbers<T>.Two;
	private static readonly T Three = Numbers<T>.Three;
	private static readonly T Half = Fractions<T>.Half;

	private static readonly UnivariateMoments<T> NormalizedMoments = ArgusLimitFunctions.Moments<T>();

	private static readonly T NormalizedDeviation = ArgusLimitFunctions.StandardDeviation<T>();
	private static readonly T NormalizedMode = T.One / T.Sqrt(Two);

	/// <summary>Initializes the default parameters.</summary>
	public ArgusLimitDistribution() : this(T.One) { }

	/// <summary>Initializes the limiting ARGUS law at zero shape.</summary>
	public ArgusLimitDistribution(T scale)
	{
		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		Scale = scale;

		Support = Interval.Closed(T.Zero, scale);
		ModalSet = new SingletonModalSet<T>(Mode);
	}

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => T.Zero;

	/// <summary>The upper support bound.</summary>
	public T Maximum => Scale;

	/// <summary>The interval of possible values.</summary>
	public Interval<T> Support { get; }

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(T value) => Support.Contains(value);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => Scale * NormalizedMoments.Mean;

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode => Scale * NormalizedMode;

	/// <summary>The second central moment.</summary>
	public T Variance => Scale * (Scale * NormalizedMoments.Variance);

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation => Scale * NormalizedDeviation;

	/// <summary>The third standardized moment.</summary>
	public T Skewness => NormalizedMoments.Skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public T ExcessKurtosis => NormalizedMoments.ExcessKurtosis;

	/// <summary>The fourth standardized moment.</summary>
	public T Kurtosis => NormalizedMoments.Kurtosis;

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => T.Log(Scale) + Numbers<T>.Five / Numbers<T>.Three - T.Log(Numbers<T>.Six);

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet { get; }

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

	#endregion

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Minimum) || NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.Zero;

		var y = x / Scale;
		var u = ComplementarySquare(x);

		return Three * y * T.Sqrt(u) / Scale;
	}

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Minimum) || NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.NegativeInfinity;

		return T.Log(Three) + LogNormalizedValue(x) + Half * LogComplementarySquare(x) - T.Log(Scale);
	}

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.One;

		var y = x / Scale;
		var s = T.Sqrt(ComplementarySquare(x));

		var result = y * y * ((T.One + s + s * s) / (T.One + s));

		return T.Clamp(result, T.Zero, T.One);
	}

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.NegativeInfinity;

		if (NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.Zero;

		var s = T.Sqrt(ComplementarySquare(x));
		var result = Two * LogNormalizedValue(x) + T.LogP1(s + s * s) - T.LogP1(s);

		return T.Min(T.Zero, result);
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override T Quantile(T p)
	{
		ValidateProbability(p);

		if (NumericUtils.AreEqual(p, T.Zero))
			return Minimum;

		if (NumericUtils.AreEqual(p, T.One))
			return Maximum;

		var q = T.Cbrt(T.One - p);
		var ratio = (T.One + q) / (T.One + q + q * q);

		return Scale * (T.Sqrt(p) * T.Sqrt(ratio));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.One;

		if (NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.Zero;

		var u = ComplementarySquare(x);

		return u * T.Sqrt(u);
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.NegativeInfinity;

		return Three * Half * LogComplementarySquare(x);
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x) || NumericUtils.GreaterThan(x, Maximum))
			return T.NaN;

		if (NumericUtils.AreEqual(x, Maximum))
			return T.PositiveInfinity;

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.NegativeInfinity;

		return T.Log(Three) + LogNormalizedValue(x) - T.Log(Scale) - LogComplementarySquare(x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
		=> ArgusLimitFunctions.RawMoment(Scale, order);

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
		=> ArgusLimitFunctions.CentralMoment(Scale, order);

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> ArgusLimitFunctions.StandardizedMoment<T>(order);

	#region Numerical Helpers

	private T ComplementarySquare(T x)
	{
		var y = x / Scale;
		return (Scale - x) / Scale * (T.One + y);
	}

	private T LogComplementarySquare(T x)
	{
		var y = x / Scale;

		if (NumericUtils.LessThanOrEqual(y, Half))
			return T.LogP1(-y * y);

		return T.Log((Scale - x) / Scale) + T.LogP1(y);
	}

	private T LogNormalizedValue(T x)
	{
		var y = x / Scale;
		return NumericUtils.GreaterThan(y, T.Zero) ? T.Log(y) : T.Log(x) - T.Log(Scale);
	}

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Argus Limit Distribution [Scale = {Scale}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is ArgusLimitDistribution<T> other && Scale.Equals(other.Scale);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(ArgusLimitDistribution<T>), Scale);

	#endregion
}
