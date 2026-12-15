using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Represents the Yule–Simon distribution on positive integers.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public sealed class YuleSimonDistribution<TInteger, TReal> :
	DiscreteDistribution<TInteger, TReal>,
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
	
	private readonly double _rho;
	private readonly double _logRho;
	
	/// <summary>Initializes the default parameters.</summary>
	public YuleSimonDistribution() : this(Two) { }

	/// <summary>Initializes the Yule–Simon distribution on positive integers.</summary>
	public YuleSimonDistribution(TReal rho)
	{
		MathArgumentException.ThrowIfNotFinite(rho);
		MathArgumentException.ThrowIfNegativeOrZero(rho);

		Rho = rho;

		_rho = double.CreateChecked(rho);
		_logRho = Math.Log(_rho);
	}
	
	/// <summary>The Yule–Simon shape parameter.</summary>
	public TReal Rho { get; }

	#region Classification

	/// <summary>Whether the mean is finite.</summary>
	public bool HasFiniteMean => Rho > TReal.One;

	/// <summary>Whether the variance is finite.</summary>
	public bool HasFiniteVariance => Rho > Two;

	/// <summary>Whether the skewness is finite.</summary>
	public bool HasFiniteSkewness => Rho > Three;

	/// <summary>Whether the excess kurtosis is finite.</summary>
	public bool HasFiniteExcessKurtosis => Rho > Four;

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
	public TReal Mean => Rho <= TReal.One ? TReal.PositiveInfinity : TReal.One + TReal.One / (Rho - TReal.One);

	/// <summary>The second central moment.</summary>
	public TReal Variance => StandardDeviation * StandardDeviation;

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation
	{
		get
		{
			if (Rho <= TReal.One)
				return TReal.NaN;

			if (Rho <= Two)
				return TReal.PositiveInfinity;

			return Mean / TReal.Sqrt(Rho - Two);
		}
	}

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness
	{
		get
		{
			if (Rho <= Two)
				return TReal.NaN;

			if (Rho <= Three)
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
			if (Rho <= Two)
				return TReal.NaN;

			if (Rho <= Four)
				return TReal.PositiveInfinity;

			var r = TReal.One / Rho;
			var r2 = r * r;
			var r3 = r2 * r;

			var numerator =
				TReal.One
				+ r
				- TReal.CreateChecked(6) * r2
				- Two * r3;

			var denominator =
				(TReal.One - Three * r)
				* (TReal.One - Four * r);

			return Rho * (numerator / denominator)
				+ TReal.CreateChecked(5)
				+ TReal.CreateChecked(12)
				  / (Rho - Three)
				- TReal.CreateChecked(6) * r;
		}
	}

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random) => YuleSimonSampler.Sample<TInteger, TReal>(random, Rho);

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
		=> TReal.CreateSaturating(Math.Exp(LogMassCore(x)));

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
		=> TReal.CreateSaturating(LogMassCore(x));

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.Zero;

		return TReal.CreateSaturating(-double.ExpM1(LogSurvivalCore(BigInteger.CreateChecked(x))));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.NegativeInfinity;

		var logSurvival = LogSurvivalCore(BigInteger.CreateChecked(x));

		var result = logSurvival < -Math.Log(2.0)
			? double.LogP1(-Math.Exp(logSurvival))
			: Math.Log(-double.ExpM1(logSurvival));

		return TReal.CreateSaturating(result);
	}

	private double LogMassCore(TInteger x)
	{
		if (x < TInteger.One)
			return double.NegativeInfinity;

		var k = BigInteger.CreateChecked(x);

		// P(X = k) = rho / k * P(X > k).
		return _logRho - BigInteger.Log(k) + LogSurvivalCore(k);
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);

		if (p == TReal.Zero)
			return Minimum;

		if (p == TReal.One)
			throw new OverflowException("The quantile at probability 1 is infinite.");

		var target = double.LogP1(-double.CreateChecked(p));

		return DiscreteProbability.Quantile<TInteger>(k => LogSurvivalCore(k) <= target, new BigInteger(double.MaxValue));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.One;

		return TReal.CreateSaturating(Math.Exp(LogSurvivalCore(BigInteger.CreateChecked(x))));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.Zero;

		return TReal.CreateSaturating(LogSurvivalCore(BigInteger.CreateChecked(x)));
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

	private double LogSurvivalCore(BigInteger x)
	{
		if (x < BigInteger.One)
			return 0.0;

		return YuleSimonFunctions.LogSurvival(double.CreateChecked(x), _rho);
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
