using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Zeta;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Evaluates probability functions for the zeta distribution on positive integers.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
internal sealed class ZetaFunctions<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly TReal _s;
	private readonly TReal _zeta;
	private readonly TReal _logZeta;
	private readonly TReal _mean;
	private readonly TReal _variance;
	private readonly TReal _skewness;
	private readonly TReal _excessKurtosis;

	/// <summary>Initializes the zeta functions.</summary>
	public ZetaFunctions(TReal s)
	{
		_s = s;
		_zeta = HurwitzZetaFunction<TReal>.Calculate(_s, TReal.One);
		_logZeta = TReal.Log(_zeta);

		_mean = CalculateMean();
		_variance = CalculateVariance();
		_skewness = CalculateSkewness();
		_excessKurtosis = CalculateExcessKurtosis();
	}

	/// <summary>The normalizing constant.</summary>
	public TReal NormalizationConstant => _zeta;

	#region Classification

	/// <summary>Whether the mean is finite.</summary>
	public bool HasFiniteMean => NumericUtils.GreaterThan(_s, Numbers<TReal>.Two);

	/// <summary>Whether the variance is finite.</summary>
	public bool HasFiniteVariance => NumericUtils.GreaterThan(_s, Numbers<TReal>.Three);

	/// <summary>Whether the skewness is finite.</summary>
	public bool HasFiniteSkewness => NumericUtils.GreaterThan(_s, Numbers<TReal>.Four);

	/// <summary>Whether the excess kurtosis is finite.</summary>
	public bool HasFiniteExcessKurtosis => NumericUtils.GreaterThan(_s, Numbers<TReal>.Five);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => _mean;

	/// <summary>The second central moment.</summary>
	public TReal Variance => _variance;

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => TReal.Sqrt(_variance);

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => _skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => _excessKurtosis;

	#endregion

	#region Probability Functions

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public TReal ProbabilityMass(TInteger x)
		=> TReal.Exp(LogMassCore(x));

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public TReal LogProbabilityMass(TInteger x)
		=> LogMassCore(x);

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public TReal CumulativeDistribution(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.Zero;

		return CumulativeCore(BigInteger.CreateChecked(x));
	}

	private TReal LogMassCore(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.NegativeInfinity;

		var integer = BigInteger.CreateChecked(x);

		return -_s * IntegerRatio.Log<TReal>(integer, BigInteger.One) - _logZeta;
	}

	private TReal CumulativeCore(BigInteger x)
	{
		if (x < BigInteger.One)
			return TReal.Zero;

		if (x <= 64)
		{
			var count = (int)x;
			var sum = TReal.Zero;

			for (var k = 1; k <= count; k++)
				sum += TReal.Exp(-_s * TReal.Log(TReal.CreateChecked(k)) - _logZeta);

			return TReal.Clamp(sum, TReal.Zero, TReal.One);
		}

		return TReal.Clamp(-TReal.ExpM1(LogSurvivalCore(x)), TReal.Zero, TReal.One);
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public TInteger Quantile(TReal p)
	{
		if (NumericUtils.AreEqual(p, TReal.Zero))
			return TInteger.One;

		if (NumericUtils.AreEqual(p, TReal.One))
		{
			throw new OverflowException("The quantile at probability 1 is infinite.");
		}

		var probability = p;
		var upperTail = NumericUtils.GreaterThan(probability, Fractions<TReal>.Half);
		var target = upperTail
			? TReal.LogP1(-probability)
			: probability;

		bool IsBelowQuantile(BigInteger k)
		{
			return upperTail
				? NumericUtils.GreaterThan(LogSurvivalCore(k), target)
				: NumericUtils.LessThan(CumulativeCore(k), target);
		}

		return DiscreteProbability.Quantile<TInteger>(k => !IsBelowQuantile(k), BigInteger.CreateChecked(TReal.BitDecrement(TReal.PositiveInfinity)));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.One;

		return SurvivalCore(BigInteger.CreateChecked(x));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.Zero;

		return LogSurvivalCore(BigInteger.CreateChecked(x));
	}

	#endregion

	#region Moments

	private TReal CalculateMean()
		=> RawMomentCore(1);

	private TReal CalculateSkewness()
	{
		if (NumericUtils.LessThanOrEqual(_s, Numbers<TReal>.Three))
			return TReal.NaN;

		if (NumericUtils.LessThanOrEqual(_s, Numbers<TReal>.Four))
			return TReal.PositiveInfinity;

		if (!(NumericUtils.GreaterThan(_variance, TReal.Zero)))
			return TReal.NaN;

		var second = RawMomentCore(2);
		var third = RawMomentCore(3);
		var centralMoment = third - Numbers<TReal>.Three * _mean * second + Numbers<TReal>.Two * _mean * _mean * _mean;

		return centralMoment / (_variance * TReal.Sqrt(_variance));
	}

	private TReal CalculateExcessKurtosis()
	{
		if (NumericUtils.LessThanOrEqual(_s, Numbers<TReal>.Three))
			return TReal.NaN;

		if (NumericUtils.LessThanOrEqual(_s, Numbers<TReal>.Five))
			return TReal.PositiveInfinity;

		if (!(NumericUtils.GreaterThan(_variance, TReal.Zero)))
			return TReal.NaN;

		var second = RawMomentCore(2);
		var third = RawMomentCore(3);
		var fourth = RawMomentCore(4);

		var meanSquared = _mean * _mean;
		var centralMoment = fourth - Numbers<TReal>.Four * _mean * third + Numbers<TReal>.Six * meanSquared * second - Numbers<TReal>.Three * meanSquared * meanSquared;

		return centralMoment / (_variance * _variance) - Numbers<TReal>.Three;
	}

	#endregion

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public TReal RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);
		return RawMomentCore(order);
	}

	private TReal RawMomentCore(int order)
	{
		if (order == 0)
			return TReal.One;

		if (NumericUtils.LessThanOrEqual(_s, TReal.CreateChecked(order) + TReal.One))
			return TReal.PositiveInfinity;

		return HurwitzZetaFunction<TReal>.Calculate(_s - TReal.CreateChecked(order), TReal.One) / _zeta;
	}

	#endregion

	#region Numerical Helpers

	private TReal SurvivalCore(BigInteger x)
		=> TReal.Exp(LogSurvivalCore(x));

	private TReal LogSurvivalCore(BigInteger x)
	{
		if (x < BigInteger.One)
			return TReal.Zero;

		var q = TReal.CreateSaturating(x + BigInteger.One);
		var logTail = HurwitzZetaFunction<TReal>.LogCalculate(_s, q);

		return TReal.Min(TReal.Zero, logTail - _logZeta);
	}

	private TReal CalculateVariance()
	{
		if (NumericUtils.LessThanOrEqual(_s, Numbers<TReal>.Two))
			return TReal.NaN;

		if (NumericUtils.LessThanOrEqual(_s, Numbers<TReal>.Three))
			return TReal.PositiveInfinity;

		var second = RawMomentCore(2);

		return TReal.Max(TReal.Zero, TReal.FusedMultiplyAdd(-_mean, _mean, second));
	}

	#endregion
}
