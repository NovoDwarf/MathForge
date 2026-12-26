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

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>Represents the arcsine law on a bounded interval.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class ArcsinDistribution<T> : ContinuousDistribution<T>,
	IUnivariateMoments<T>,
	IRawMoments<T>,
	ICentralMoments<T>,
	IStandardizedMoments<T>,
	IIntervalSupport<T>,
	IMultipleModes<T>,
	IHazardFunction<T>,
	IDifferentialEntropy<T>
	where T : IFloatingPointIeee754<T>
{
	private static readonly T Half = Fractions<T>.Half;
	private static readonly T Two = Numbers<T>.Two;

	private static readonly IReadOnlyList<T> ModeValues = Array.AsReadOnly<T>([T.Zero, T.One]);
	private static readonly IModalSet<T> ModeSet = new FiniteModalSet<T>(ModeValues);

	private static readonly Interval<T> SupportInterval = Interval.Closed(T.Zero, T.One);

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => T.Zero;

	/// <summary>The upper support bound.</summary>
	public T Maximum => T.One;

	/// <summary>The interval of possible values.</summary>
	public Interval<T> Support => SupportInterval;

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(T value) => Support.Contains(value);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => Half;

	/// <inheritdoc />
	public override T Median => Half;

	/// <summary>The second central moment.</summary>
	public T Variance => Fractions<T>.Eighth;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation => T.Sqrt(Variance);

	/// <summary>The third standardized moment.</summary>
	public T Skewness => T.Zero;

	/// <summary>The fourth standardized moment minus three.</summary>
	public T ExcessKurtosis => -Fractions<T>.ThreeHalves;

	/// <summary>The fourth standardized moment.</summary>
	public T Kurtosis => Fractions<T>.ThreeHalves;

	/// <summary>The locations of maximal probability mass.</summary>
	public IReadOnlyList<T> Modes => ModeValues;

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet => ModeSet;

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => T.Log(T.Pi / Numbers<T>.Four);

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

		if (NumericUtils.LessThan(x, T.Zero) || NumericUtils.GreaterThan(x, T.One))
			return T.Zero;

		if (NumericUtils.AreEqual(x, T.Zero) || NumericUtils.AreEqual(x, T.One))
			return T.PositiveInfinity;

		return T.One / (T.Pi * T.Sqrt(x) * T.Sqrt(T.One - x));
	}

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero) || NumericUtils.GreaterThan(x, T.One))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, T.Zero) || NumericUtils.AreEqual(x, T.One))
			return T.PositiveInfinity;

		return -Maths<T>.LnPi - Half * (T.Log(x) + T.LogP1(-x));
	}

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.One;

		if (NumericUtils.GreaterThan(x, Half))
			return T.One - LowerTail(T.One - x);

		return LowerTail(x);
	}

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.Zero;

		return NumericUtils.LessThanOrEqual(x, Half)
			? T.Log(LowerTail(x))
			: T.LogP1(-LowerTail(T.One - x));
	}

	private static T LowerTail(T x) 
		=> Two * T.AsinPi(T.Sqrt(x));

	#endregion

	/// <inheritdoc />
	[Pure]
	public override T Quantile(T p)
	{
		ValidateProbability(p);

		if (NumericUtils.AreEqual(p, T.Zero) || NumericUtils.AreEqual(p, T.One))
			return p;

		if (NumericUtils.AreEqual(p, Half))
			return Half;

		if (NumericUtils.GreaterThan(p, Half))
		{
			var cos = T.SinPi((T.One - p) * Half);

			return T.One - cos * cos;
		}

		var sin = T.SinPi(p * Half);

		return sin * sin;
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.One;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.Zero;

		return NumericUtils.GreaterThanOrEqual(x, Half)
			? LowerTail(T.One - x)
			: T.One - LowerTail(x);
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.NegativeInfinity;

		return NumericUtils.GreaterThanOrEqual(x, Half)
			? T.Log(LowerTail(T.One - x))
			: T.LogP1(-LowerTail(x));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x) || NumericUtils.GreaterThan(x, T.One))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, T.Zero) || NumericUtils.AreEqual(x, T.One))
			return T.PositiveInfinity;

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		var result = T.One;

		for (var i = 0; i < order; i++)
		{
			var k = T.CreateChecked(i + 1);
			result *= T.One - Half / k;
		}

		return result;
	}

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if ((order & 1) != 0)
			return T.Zero;

		return T.ScaleB(RawMoment(order / 2), -order);
	}

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if ((order & 1) != 0)
			return T.Zero;

		return T.ScaleB(RawMoment(order / 2), order / 2);
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> "Arcsin Distribution [Support = [0, 1]]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is ArcsinDistribution<T>;

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> typeof(ArcsinDistribution<T>).GetHashCode();

	#endregion
}
