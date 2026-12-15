using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Functions.Special.Gamma;
using MathForge.Numerical.RootFinding;
using MathForge.Numerical.Stability;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions.Gamma;

/// <summary>
/// Provides probability, moment and entropy functions
/// for the standard gamma distribution.
/// </summary>
public static class StandardGammaFunctions
{
	private const int QuantileIterations = 2200;

	#region Probability Density

	/// <summary>
	/// Calculates the probability density.
	/// </summary>
	[Pure]
	public static T ProbabilityDensity<T>(T shape, T x) where T : IFloatingPointIeee754<T> 
		=> T.Exp(LogProbabilityDensity(shape, x));
	
	/// <summary>
	/// Calculates the natural logarithm of the probability density.
	/// </summary>
	[Pure]
	public static T LogProbabilityDensity<T>(T shape, T x)
		where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);

		return LogProbabilityDensity(shape, x, T.Log(x), LogGammaFunction.Calculate(shape));
	}

	internal static T LogProbabilityDensity<T>(T shape, T x, T logX, T logGamma) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x < T.Zero || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		if (T.IsZero(x) && T.IsNegativeInfinity(logX))
		{
			if (shape < T.One)
				return T.PositiveInfinity;

			if (shape > T.One)
				return T.NegativeInfinity;

			return T.Zero;
		}

		if (shape == T.One)
			return -x;

		if (shape >= Constants<T>.AsymptoticThreshold && x > T.Zero)
		{
			var deviance = DevianceFunctions.Calculate(shape, x);

			return -deviance
			       + Fractions<T>.Half * T.Log(shape)
			       - logX
			       - Maths<T>.LnSqrtTau
			       - StirlingFunctions.LogCorrection(shape);
		}

		return (shape - T.One) * logX - x - logGamma;
	}

	#endregion

	#region Cumulative Distribution

	/// <summary>
	/// Calculates the cumulative distribution function.
	/// </summary>
	[Pure]
	public static T CumulativeDistribution<T>(T shape, T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogCumulativeDistribution(shape, x));
	
	/// <summary>
	/// Calculates the natural logarithm of the cumulative probability.
	/// </summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(T shape, T x) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);

		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero)
			return T.NegativeInfinity;

		return RegularizedGamma.LogP(shape, x);
	}

	#endregion

	#region Survival Function

	/// <summary>
	/// Calculates the survival probability.
	/// </summary>
	[Pure]
	public static T SurvivalFunction<T>(T shape, T x) where T : IFloatingPointIeee754<T> 
		=> T.Exp(LogSurvivalFunction(shape, x));
	
	/// <summary>
	/// Calculates the natural logarithm of the survival probability.
	/// </summary>
	[Pure]
	public static T LogSurvivalFunction<T>(T shape, T x) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);

		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero)
			return T.Zero;

		return RegularizedGamma.LogQ(shape, x);
	}

	#endregion

	#region Quantiles

	/// <summary>
	/// Calculates the quantile of the specified probability.
	/// </summary>
	[Pure]
	public static T Quantile<T>(T shape, T p)
		where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
	{
		ValidateShape(shape);
		MathArgumentException.ThrowIfNotProbability(p);

		if (T.IsZero(p))
			return T.Zero;

		if (p == T.One)
			return T.PositiveInfinity;

		if (shape == T.One)
			return -T.LogP1(-p);

		var upperTail = p > Fractions<T>.Half;

		var target = upperTail
			? T.LogP1(-p)
			: T.Log(p);

		bool Predicate(T x)
		{
			return upperTail
				? RegularizedGamma.LogQ(shape, x) <= target
				: RegularizedGamma.LogP(shape, x) >= target;
		}

		var (lower, upper) = ExponentialSearch.Bracket(Predicate, T.Max(T.One, shape));

		if (T.IsPositiveInfinity(upper))
			return T.PositiveInfinity;

		return Bisection.LowerBound(Predicate, lower, upper, QuantileIterations);
	}

	#endregion

	#region Hazard Functions

	/// <summary>
	/// Calculates the hazard function.
	/// </summary>
	[Pure]
	public static T HazardFunction<T>(T shape, T x) where T : IFloatingPointIeee754<T> 
		=> T.Exp(LogHazardFunction(shape, x));

	/// <summary>
	/// Calculates the natural logarithm of the hazard function.
	/// </summary>
	[Pure]
	public static T LogHazardFunction<T>(T shape, T x) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);

		if (T.IsNaN(x))
			return T.NaN;

		if (x < T.Zero)
			return T.NegativeInfinity;

		if (shape == T.One || T.IsPositiveInfinity(x))
			return T.Zero;

		if (T.IsZero(x))
		{
			return shape < T.One
				? T.PositiveInfinity
				: T.NegativeInfinity;
		}

		if (x - shape <= T.One)
			return LogProbabilityDensity(shape, x) - LogSurvivalFunction(shape, x);
		
		var fraction = RegularizedGamma.UpperContinuedFraction(shape, x);

		return -T.Log(x) - T.Log(fraction);

	}

	/// <summary>
	/// Calculates the cumulative hazard function.
	/// </summary>
	[Pure]
	public static T CumulativeHazardFunction<T>(T shape, T x) where T : IFloatingPointIeee754<T> 
		=> -LogSurvivalFunction(shape, x);

	#endregion

	#region Characteristics

	/// <summary>
	/// Calculates the univariate moment characteristics.
	/// </summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(T shape) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);

		return new UnivariateMoments<T>(
			shape,
			shape,
			Numbers<T>.Two / T.Sqrt(shape),
			Numbers<T>.Six / shape);
	}

	#endregion

	#region Raw Moments

	/// <summary>
	/// Calculates a raw moment of the specified order.
	/// </summary>
	[Pure]
	public static T RawMoment<T>(T shape, int order) where T : IFloatingPointIeee754<T> 
		=> T.Exp(LogRawMoment(shape, order));

	/// <summary>
	/// Calculates the natural logarithm of a raw moment.
	/// </summary>
	[Pure]
	public static T LogRawMoment<T>(T shape, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.Zero,
			1 => T.Log(shape),
			_ => LogGammaRatioFunction.Calculate(shape, T.CreateChecked(order))
		};
	}

	#endregion

	#region Central Moments

	/// <summary>
	/// Calculates a central moment of the specified order.
	/// </summary>
	[Pure]
	public static T CentralMoment<T>(T shape, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => shape,
			3 => Numbers<T>.Two * shape,
			_ => T.Exp(LogCentralMoment(shape, order))
		};
	}

	/// <summary>
	/// Calculates the natural logarithm of a central moment.
	/// </summary>
	[Pure]
	public static T LogCentralMoment<T>(T shape, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		var logShape = T.Log(shape);

		return LogMomentRecurrence(order, logShape, T.Zero, logShape);
	}

	#endregion

	#region Standardized Moments

	/// <summary>
	/// Calculates a standardized moment of the specified order.
	/// </summary>
	[Pure]
	public static T StandardizedMoment<T>(T shape, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => T.One,
			3 => Numbers<T>.Two / T.Sqrt(shape),
			4 => Numbers<T>.Three + Numbers<T>.Six / shape,
			_ => T.Exp(LogStandardizedMoment(shape, order))
		};
	}

	/// <summary>
	/// Calculates the natural logarithm of a standardized moment.
	/// </summary>
	[Pure]
	public static T LogStandardizedMoment<T>(T shape, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return LogMomentRecurrence(order, T.Zero, -Fractions<T>.Half * T.Log(shape), T.Zero);
	}

	#endregion

	#region Entropy

	/// <summary>
	/// Calculates the differential entropy.
	/// </summary>
	[Pure]
	public static T DifferentialEntropy<T>(T shape) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);

		if (shape == T.One)
			return T.One;

		if (shape >= Constants<T>.AsymptoticThreshold)
			return AsymptoticEntropy(shape);

		return shape
		       + LogGammaFunction.Calculate(shape)
		       + (T.One - shape)
		       * DigammaFunction.Calculate(shape);
	}

	private static T AsymptoticEntropy<T>(T shape) where T : IFloatingPointIeee754<T>
	{
		var inverse = T.One / shape;

		var correction = Constants<T>.EntropyC5;

		correction = T.FusedMultiplyAdd(correction, inverse, Constants<T>.EntropyC4);
		correction = T.FusedMultiplyAdd(correction, inverse, Constants<T>.EntropyC3);
		correction = T.FusedMultiplyAdd( correction, inverse, Constants<T>.EntropyC2);
		correction = T.FusedMultiplyAdd(correction, inverse, Constants<T>.EntropyC1);

		return Maths<T>.LnSqrtTau + Fractions<T>.Half + Fractions<T>.Half * T.Log(shape) + inverse * correction;
	}

	#endregion

	#region Internals

	private static T LogMomentRecurrence<T>(int order, T initial, T logA, T logB) where T : IFloatingPointIeee754<T>
	{
		switch (order)
		{
			case 0: return T.Zero;
			case 1: return T.NegativeInfinity;
		}

		var previous = T.NegativeInfinity;
		var current = initial;

		for (long n = 3; n <= order; n++)
		{
			var next = T.Log(T.CreateChecked(n - 1)) + LogMath.LogAddExp(logA + current, logB + previous);
			
			previous = current;
			current = next;
		}

		return current;
	}

	private static void ValidateShape<T>(T shape) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(shape);
		MathArgumentException.ThrowIfNegativeOrZero(shape);
	}

	#endregion

	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>The threshold for asymptotic approximations.</summary>
		public static readonly T AsymptoticThreshold = T.CreateChecked(16);
		
		/// <summary>The first entropy coefficient (-1/3).</summary>
		public static readonly T EntropyC1 = -T.One / Numbers<T>.Three;

		/// <summary>The second entropy coefficient (-1/12).</summary>
		public static readonly T EntropyC2 = -T.One / T.CreateChecked(12);

		/// <summary>The third entropy coefficient (-1/90).</summary>
		public static readonly T EntropyC3 = -T.One / T.CreateChecked(90);

		/// <summary>The fourth entropy coefficient (1/120).</summary>
		public static readonly T EntropyC4 = T.One / T.CreateChecked(120);

		/// <summary>The fifth entropy coefficient (1/210).</summary>
		public static readonly T EntropyC5 = T.One / T.CreateChecked(210);
	}
}