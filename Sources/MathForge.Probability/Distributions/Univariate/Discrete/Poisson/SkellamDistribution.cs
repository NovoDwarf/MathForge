using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Core.Attributes;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Poisson;

/// <summary>Represents the difference of two independent Poisson counts.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public sealed class SkellamDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IMode<TInteger>,
	ISurvivalFunction<TInteger, TReal>,
	IProbabilityGeneratingFunction<TReal>,
	ICumulants<TReal>
	where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly TReal _mu1;
	private readonly TReal _mu2;

	private readonly Lazy<TInteger> _mode;

	/// <summary>Initializes the default parameters.</summary>
	public SkellamDistribution() : this(TReal.One, TReal.One) { }

	/// <summary>Initializes the difference of two independent Poisson counts.</summary>
	public SkellamDistribution(TReal mu1, TReal mu2)
	{
		MathGuard.ThrowIfNotFinite(mu1);
		MathGuard.ThrowIfNegativeOrZero(mu1);

		MathGuard.ThrowIfNotFinite(mu2);
		MathGuard.ThrowIfNegativeOrZero(mu2);

		Mu1 = mu1;
		Mu2 = mu2;

		_mu1 = mu1;
		_mu2 = mu2;

		_mode = new Lazy<TInteger>(CalculateMode);
	}

	/// <summary>The mean of the first Poisson count.</summary>
	public TReal Mu1 { get; }

	/// <summary>The mean of the subtracted Poisson count.</summary>
	public TReal Mu2 { get; }

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => NumericUtils.AreEqual(Mu1, Mu2);

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => Mu1 - Mu2;

	/// <inheritdoc />
	public override TInteger Median => IsSymmetric ? TInteger.Zero : base.Median;

	/// <summary>A point at which the density or mass is maximal.</summary>
	public TInteger Mode => _mode.Value;

	/// <summary>The second central moment.</summary>
	public TReal Variance => Mu1 + Mu2;

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => TReal.Hypot(TReal.Sqrt(Mu1), TReal.Sqrt(Mu2));

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness
	{
		get
		{
			var sigma = StandardDeviation;
			return ((Mu1 / sigma - Mu2 / sigma) / sigma) / sigma;
		}
	}

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis
	{
		get
		{
			var inverseSigma = TReal.One / StandardDeviation;
			return inverseSigma * inverseSigma;
		}
	}

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
		=> SkellamSampler.Sample<TInteger, TReal>(random, Mu1, Mu2);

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
		=> SkellamFunctions.CumulativeDistribution(TReal.CreateChecked(x), _mu1, _mu2);

	private TReal LogMassCore(TInteger x)
		=> SkellamFunctions.LogProbabilityMass(TReal.CreateChecked(x), _mu1, _mu2);

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
		=> SkellamFunctions.LogCumulativeDistribution(TReal.CreateChecked(x), _mu1, _mu2);

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);

		MathGuard.ThrowIfZero(p, MathGuardExceptionKind.Overflow, null, "The endpoint quantile is infinite.");
		MathGuard.ThrowIfEquals(p, TReal.One, MathGuardExceptionKind.Overflow, null, "The endpoint quantile is infinite.");

		if (IsSymmetric && NumericUtils.AreEqual(p, Fractions<TReal>.Half))
			return TInteger.Zero;

		var probability = p;
		var upperTail = NumericUtils.GreaterThan(probability, Fractions<TReal>.Half);

		var target = upperTail
			? TReal.LogP1(-probability)
			: probability;

		bool IsBelowQuantile(BigInteger k)
		{
			var x = TReal.CreateChecked(k);

			return upperTail
				? NumericUtils.GreaterThan(SkellamFunctions.LogSurvivalFunction(x, _mu1, _mu2), target)
				: NumericUtils.LessThan(SkellamFunctions.CumulativeDistribution(x, _mu1, _mu2), target);
		}

		var center = BigInteger.CreateChecked(TReal.Floor(_mu1 - _mu2));

		var step = BigInteger.One;

		BigInteger low;
		BigInteger high;

		if (IsBelowQuantile(center))
		{
			low = center;
			high = center + step;

			while (IsBelowQuantile(high))
			{
				low = high;
				step <<= 1;
				high = center + step;
			}
		}
		else
		{
			high = center;
			low = center - step;

			while (!IsBelowQuantile(low))
			{
				high = low;
				step <<= 1;
				low = center - step;
			}
		}

		return TInteger.CreateChecked(Bisection.LowerBound(k => !IsBelowQuantile(k), low, high));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
		=> SkellamFunctions.SurvivalFunction(TReal.CreateChecked(x), _mu1, _mu2);

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
		=> SkellamFunctions.LogSurvivalFunction(TReal.CreateChecked(x), _mu1, _mu2);

	#endregion

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public TReal Cumulant(int order)
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		return (order & 1) == 0
			? Mu1 + Mu2
			: Mu1 - Mu2;
	}

	#region Generating Functions

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
		=> SkellamFunctions.ProbabilityGeneratingFunction(Mu1, Mu2, z);

	/// <summary>Calculates the natural logarithm of the probability generating function.</summary>
	[Pure]
	public TReal LogProbabilityGeneratingFunction(TReal z)
		=> SkellamFunctions.LogProbabilityGeneratingFunction(Mu1, Mu2, z);

	#endregion

	private TInteger CalculateMode()
	{
		if (IsSymmetric)
			return TInteger.Zero;

		var k = BigInteger.CreateChecked(TReal.Floor(_mu1 - _mu2));

		TReal LogMass(BigInteger value)
		{
			return SkellamFunctions.LogProbabilityMass(TReal.CreateChecked(value), _mu1, _mu2);
		}

		var current = LogMass(k);

		while (true)
		{
			var left = LogMass(k - BigInteger.One);
			var right = LogMass(k + BigInteger.One);

			if (NumericUtils.GreaterThan(left, current) && NumericUtils.GreaterThanOrEqual(left, right))
			{
				k -= BigInteger.One;
				current = left;
				continue;
			}

			if (NumericUtils.GreaterThan(right, current))
			{
				k += BigInteger.One;
				current = right;
				continue;
			}

			return TInteger.CreateChecked(k);
		}
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Skellam Distribution [Mu1 = {Mu1}, Mu2 = {Mu2}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is SkellamDistribution<TInteger, TReal> other && Mu1.Equals(other.Mu1) && Mu2.Equals(other.Mu2);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(SkellamDistribution<TInteger, TReal>), Mu1, Mu2);

	#endregion
}
