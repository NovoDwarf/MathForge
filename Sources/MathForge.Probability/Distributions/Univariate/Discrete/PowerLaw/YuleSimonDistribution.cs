using System.Numerics;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Represents the Yule–Simon distribution on positive integers.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public sealed class YuleSimonDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IMode<TInteger>,
	ILowerBoundedSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	ISupport<TInteger>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private static readonly TReal Two = Numbers<TReal>.Two;
	private static readonly TReal Three = Numbers<TReal>.Three;
	private static readonly TReal Four = Numbers<TReal>.Four;

	private readonly TReal _rho;
	private readonly TReal _logRho;

	/// <summary>Initializes the default parameters.</summary>
	public YuleSimonDistribution() : this(Two) { }

	/// <summary>Initializes the Yule–Simon distribution on positive integers.</summary>
	public YuleSimonDistribution(TReal rho)
	{
		MathGuard.ThrowIfNotFinite(rho);
		MathGuard.ThrowIfNegativeOrZero(rho);

		Rho = rho;

		_rho = rho;
		_logRho = TReal.Log(_rho);
	}

	/// <summary>The Yule–Simon shape parameter.</summary>
	public TReal Rho { get; }

	#region Classification

	/// <summary>Whether the mean is finite.</summary>
	public bool HasFiniteMean => NumericUtils.GreaterThan(Rho, TReal.One);

	/// <summary>Whether the variance is finite.</summary>
	public bool HasFiniteVariance => NumericUtils.GreaterThan(Rho, Two);

	/// <summary>Whether the skewness is finite.</summary>
	public bool HasFiniteSkewness => NumericUtils.GreaterThan(Rho, Three);

	/// <summary>Whether the excess kurtosis is finite.</summary>
	public bool HasFiniteExcessKurtosis => NumericUtils.GreaterThan(Rho, Four);

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum => TInteger.One;

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => value >= Minimum;

	#endregion

	#region Characteristics

	/// <summary>A point at which the density or mass is maximal.</summary>
	public TInteger Mode => TInteger.One;

	/// <summary>The expected value.</summary>
	public TReal Mean => NumericUtils.LessThanOrEqual(Rho, TReal.One) ? TReal.PositiveInfinity : TReal.One + TReal.One / (Rho - TReal.One);

	/// <summary>The second central moment.</summary>
	public TReal Variance => StandardDeviation * StandardDeviation;

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation
	{
		get
		{
			if (NumericUtils.LessThanOrEqual(Rho, TReal.One))
				return TReal.NaN;

			if (NumericUtils.LessThanOrEqual(Rho, Two))
				return TReal.PositiveInfinity;

			return Mean / TReal.Sqrt(Rho - Two);
		}
	}

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness
	{
		get
		{
			if (NumericUtils.LessThanOrEqual(Rho, Two))
				return TReal.NaN;

			if (NumericUtils.LessThanOrEqual(Rho, Three))
				return TReal.PositiveInfinity;

			return TReal.Sqrt(Rho - Two)
				* (TReal.One + Four / (Rho - Three))
				* (TReal.One + TReal.One / Rho);
		}
	}

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis
	{
		get
		{
			if (NumericUtils.LessThanOrEqual(Rho, Two))
				return TReal.NaN;

			if (NumericUtils.LessThanOrEqual(Rho, Four))
				return TReal.PositiveInfinity;

			var r = TReal.One / Rho;
			var r2 = r * r;
			var r3 = r2 * r;

			var numerator = TReal.One + r - Numbers<TReal>.Six * r2 - Two * r3;
			var denominator = (TReal.One - Three * r) * (TReal.One - Four * r);

			return Rho * (numerator / denominator) + Numbers<TReal>.Five + Numbers<TReal>.Twelve / (Rho - Three) - Numbers<TReal>.Six * r;
		}
	}

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random) => YuleSimonSampler<TReal>.Sample<TInteger>(random, Rho);

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
		=> TReal.Exp(LogMassCore(x));

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
		=> LogMassCore(x);

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.Zero;

		return -TReal.ExpM1(LogSurvivalCore(BigInteger.CreateChecked(x)));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.NegativeInfinity;

		var logSurvival = LogSurvivalCore(BigInteger.CreateChecked(x));

		var result = NumericUtils.LessThan(logSurvival, -Logs<TReal>.NaturalTwo)
			? TReal.LogP1(-TReal.Exp(logSurvival))
			: TReal.Log(-TReal.ExpM1(logSurvival));

		return result;
	}

	private TReal LogMassCore(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.NegativeInfinity;

		var k = BigInteger.CreateChecked(x);

		// P(X = k) = rho / k * P(X > k).
		return _logRho - IntegerRatio.Log<TReal>(k, BigInteger.One) + LogSurvivalCore(k);
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);

		if (NumericUtils.AreEqual(p, TReal.Zero))
			return Minimum;

		MathGuard.ThrowIfEquals(p, TReal.One, MathGuardExceptionKind.Overflow, null, "The quantile at probability 1 is infinite.");

		var target = TReal.LogP1(-p);

		return DiscreteProbability.Quantile<TInteger>(Reached, BigInteger.CreateChecked(TReal.BitDecrement(TReal.PositiveInfinity)));

		bool Reached(BigInteger k)
		{
			var logSurvival = LogSurvivalCore(k);
			
			return NumericUtils.LessThanOrEqual(logSurvival, target) || (NumericUtils.LessThanOrEqual(logSurvival, TReal.BitIncrement(target)) &&
				NumericUtils.GreaterThanOrEqual(-TReal.ExpM1(logSurvival), p));
		}
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.One;

		return TReal.Exp(LogSurvivalCore(BigInteger.CreateChecked(x)));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.Zero;

		return LogSurvivalCore(BigInteger.CreateChecked(x));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
		=> TReal.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public TReal LogHazardFunction(TInteger x)
	{
		if (!Contains(x))
			return TReal.NaN;

		if (x == Minimum)
			return LogProbabilityMass(x);

		return DiscreteProbability.LogHazard(LogProbabilityMass(x), LogSurvivalFunction(x - TInteger.One));
	}

	#endregion

	private TReal LogSurvivalCore(BigInteger x)
	{
		if (x < BigInteger.One)
			return TReal.Zero;

		return YuleSimonFunctions<TReal>.LogSurvival(TReal.CreateChecked(x), _rho);
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Yule-Simon Distribution [Rho = {Rho}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is YuleSimonDistribution<TInteger, TReal> other && Rho.Equals(other.Rho);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(YuleSimonDistribution<TInteger, TReal>), Rho);

	#endregion
}
