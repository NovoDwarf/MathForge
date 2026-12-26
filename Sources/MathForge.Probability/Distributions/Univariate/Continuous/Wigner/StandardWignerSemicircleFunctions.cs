using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Wigner;

/// <summary>Evaluates probability functions for the Wigner semicircle distribution centered at zero.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
public static class StandardWignerSemicircleFunctions<T>
	where T : IFloatingPointIeee754<T>
{
	private static readonly T Two = Numbers<T>.Two;
	private static readonly T Three = Numbers<T>.Three;
	private static readonly T Half = Fractions<T>.Half;
	
	private static readonly T LogTwoOverPi = T.Log(Two / T.Pi);
	private static readonly T SmallAngle = Fractions<T>.Eighth;
	
	private static readonly T C0 = Two / Numbers<T>.Three;
	private static readonly T C1 = -Two / T.CreateChecked(15);
	private static readonly T C2 = Numbers<T>.Four / T.CreateChecked(315);
	private static readonly T C3 = -Two / T.CreateChecked(2835);

	#region Probability Functions

	/// <summary>Evaluates the probability density.</summary>
	[Pure]
	public static T ProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		var absoluteX = T.Abs(x);

		if (NumericUtils.GreaterThanOrEqual(absoluteX, T.One))
			return T.Zero;

		var root = T.Sqrt((T.One - absoluteX) * (T.One + absoluteX));

		return Two / T.Pi * root;
	}

	/// <summary>Calculates the natural logarithm of the probability density.</summary>
	[Pure]
	public static T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		var absoluteX = T.Abs(x);

		if (NumericUtils.GreaterThanOrEqual(absoluteX, T.One))
			return T.NegativeInfinity;

		return LogTwoOverPi + Half * (T.LogP1(-absoluteX) + T.LogP1(absoluteX));
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public static T CumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, -T.One))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.One;

		if (NumericUtils.AreEqual(x, T.Zero))
			return Half;

		var tail = TailProbability(T.Abs(x));

		return NumericUtils.LessThan(x, T.Zero)
			? tail
			: T.One - tail;
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public static T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, -T.One))
			return T.NegativeInfinity;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.Zero;

		if (NumericUtils.AreEqual(x, T.Zero))
			return -T.Log(Two);

		var logTail = LogTailProbability(T.Abs(x));

		return NumericUtils.LessThan(x, T.Zero)
			? logTail
			: T.LogP1(-T.Exp(logTail));
	}

	private static T TailProbability(T absoluteX)
	{
		if (NumericUtils.GreaterThanOrEqual(absoluteX, T.One))
			return T.Zero;

		if (NumericUtils.AreEqual(absoluteX, T.Zero))
			return Half;

		var theta = T.Acos(absoluteX);

		if (NumericUtils.LessThan(theta, SmallAngle))
		{
			var square = theta * theta;

			return theta * square * EvaluateTailPolynomial(square) / T.Pi;
		}

		var root = T.Sqrt((T.One - absoluteX) * (T.One + absoluteX));

		return T.Clamp((theta - absoluteX * root) / T.Pi, T.Zero, Half);
	}

	private static T LogTailProbability(T absoluteX)
	{
		if (NumericUtils.GreaterThanOrEqual(absoluteX, T.One))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(absoluteX, T.Zero))
			return -T.Log(Two);

		var theta = T.Acos(absoluteX);

		if (NumericUtils.GreaterThanOrEqual(theta, SmallAngle))
			return T.Log(TailProbability(absoluteX));

		var square = theta * theta;

		return Three * T.Log(theta) + T.Log(EvaluateTailPolynomial(square)) - Maths<T>.LnPi;
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public static T Quantile(T p)
	{
		MathGuard.ThrowIfNotProbability(p);

		if (NumericUtils.AreEqual(p, T.Zero))
			return -T.One;

		if (NumericUtils.AreEqual(p, T.One))
			return T.One;

		if (NumericUtils.AreEqual(p, Half))
			return T.Zero;

		var lowerTail = NumericUtils.LessThan(p, Half);

		var target = lowerTail
			? p
			: T.One - p;

		var low = T.Zero;
		var high = T.One;

		// TailProbability is monotonically decreasing.
		const int maxIterations = 2200;

		for (var i = 0; i < maxIterations; i++)
		{
			var middle = low + (high - low) * Half;

			if (NumericUtils.AreEqual(middle, low) || NumericUtils.AreEqual(middle, high))
				break;

			var probability = TailProbability(middle);

			if (NumericUtils.AreEqual(probability, target))
				return lowerTail ? -middle : middle;

			if (NumericUtils.GreaterThan(probability, target))
				low = middle;
			else
				high = middle;
		}

		var result = low + (high - low) * Half;

		return lowerTail ? -result : result;
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public static T SurvivalFunction(T x) => CumulativeDistribution(-x);

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public static T LogSurvivalFunction(T x) => LogCumulativeDistribution(-x);

	#endregion

	private static T EvaluateTailPolynomial(T square)
	{
		var result = T.FusedMultiplyAdd(C3, square, C2);

		result = T.FusedMultiplyAdd(result, square, C1);

		return T.FusedMultiplyAdd(result, square, C0);
	}
}
