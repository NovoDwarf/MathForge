using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

public static partial class StandardGammaFunctions
{
	#region Moments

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
		MathGuard.ThrowIfNegative(order);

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
		MathGuard.ThrowIfNegative(order);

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
		MathGuard.ThrowIfNegative(order);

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
		MathGuard.ThrowIfNegative(order);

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
		MathGuard.ThrowIfNegative(order);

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

		if (NumericUtils.AreEqual(shape, T.One))
			return T.One;

		if (NumericUtils.GreaterThanOrEqual(shape, Constants<T>.AsymptoticThreshold))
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
}
