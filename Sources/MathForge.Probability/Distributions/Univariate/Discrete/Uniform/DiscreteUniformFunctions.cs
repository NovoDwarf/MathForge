using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Integers;

namespace MathForge.Distributions.Univariate.Discrete.Uniform;

/// <summary>Evaluates probability functions for a uniform law on consecutive integers.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
internal sealed class DiscreteUniformFunctions<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly BigInteger _minimum;
	private readonly BigInteger _maximum;
	private readonly TReal _logSize;

	/// <summary>Initializes the discrete uniform functions.</summary>
	public DiscreteUniformFunctions(TInteger minimum, TInteger maximum)
	{
		Minimum = minimum;
		Maximum = maximum;

		_minimum = BigInteger.CreateChecked(minimum);
		_maximum = BigInteger.CreateChecked(maximum);
		Size = _maximum - _minimum + BigInteger.One;
		_logSize = IntegerRatio.Log<TReal>(Size, BigInteger.One);
	}

	/// <summary>Gets the number of equally likely integers, including both endpoints.</summary>
	public BigInteger Size { get; }

	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => Size.IsOne;

	#region Support

	private TInteger Minimum { get; }

	private TInteger Maximum { get; }

	/// <summary>The lower bound.</summary>
	public BigInteger LowerBound => _minimum;

	/// <summary>Gets the difference between the largest and smallest supported integers.</summary>
	public BigInteger Range => Size - BigInteger.One;

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => IntegerRatio.Calculate<TReal>(_minimum + _maximum, new BigInteger(2));

	/// <summary>The 0.5 quantile.</summary>
	public TInteger Median => TInteger.CreateChecked(_minimum + (Range >> 1));

	/// <summary>The second central moment.</summary>
	public TReal Variance => IntegerRatio.Calculate<TReal>(Range * (Size + BigInteger.One), new BigInteger(12));

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation
	{
		get
		{
			if (IsDegenerate)
				return TReal.Zero;

			var logVariance = IntegerRatio.Log<TReal>(Range, BigInteger.One) + IntegerRatio.Log<TReal>(Size + BigInteger.One, BigInteger.One) - TReal.Log(Numbers<TReal>.Twelve);

			return TReal.Exp(Fractions<TReal>.Half * logVariance);
		}
	}

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => IsDegenerate ? TReal.NaN : TReal.Zero;

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis
	{
		get
		{
			if (IsDegenerate)
				return TReal.NaN;

			var squared = Size * Size;

			return IntegerRatio.Calculate<TReal>(
				-6 * (squared + BigInteger.One),
				5 * (squared - BigInteger.One));
		}
	}

	/// <summary>The Shannon entropy.</summary>
	public TReal Entropy => _logSize;

	#endregion

	#region Probability Functions

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public TReal ProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.Zero;

		return IntegerRatio.Calculate<TReal>(BigInteger.One, Size);
	}

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public TReal LogProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NegativeInfinity;

		return -_logSize;
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public TReal CumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.One;

		var count = BigInteger.CreateChecked(x) - _minimum + BigInteger.One;

		return IntegerRatio.Calculate<TReal>(count, Size);
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x >= Maximum)
			return TReal.Zero;

		var count = BigInteger.CreateChecked(x) - _minimum + BigInteger.One;

		return IntegerRatio.Log<TReal>(count, Size);
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public TInteger Quantile(TReal p)
	{
		if (NumericUtils.AreEqual(p, TReal.Zero) || IsDegenerate)
			return Minimum;

		if (NumericUtils.AreEqual(p, TReal.One))
			return Maximum;

		var offset = IntegerProbability.CeilingProduct(Size, p) - BigInteger.One;

		return TInteger.CreateChecked(_minimum + offset);
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.One;

		if (x >= Maximum)
			return TReal.Zero;

		var count = _maximum - BigInteger.CreateChecked(x);

		return IntegerRatio.Calculate<TReal>(count, Size);
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.NegativeInfinity;

		var count = _maximum - BigInteger.CreateChecked(x);

		return IntegerRatio.Log<TReal>(count, Size);
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NaN;

		var remaining = _maximum - BigInteger.CreateChecked(x) + BigInteger.One;

		return IntegerRatio.Calculate<TReal>(BigInteger.One, remaining);
	}

	#endregion
}
