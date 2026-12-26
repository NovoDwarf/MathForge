using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Uniform;

public sealed partial class UniformFunctions<T> where T : IFloatingPointIeee754<T>
{
	private UnivariateMoments<T> CalculateMoments()
	{
		var mean = T.Lerp(Minimum, Maximum, Fractions<T>.Half);

		var variance = T.Exp(
			Numbers<T>.Two * _logStandardDeviation);

		return new(
			mean,
			variance,
			T.Zero,
			-Numbers<T>.Six / Numbers<T>.Five);
	}

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return Mean;
		}

		var magnitude = T.Exp(LogAbsoluteRawMoment(order));

		return NumericUtils.LessThan(Mean, T.Zero) && (order & 1) != 0
			? -magnitude
			: magnitude;
	}

	/// <summary>Calculates the logarithm of the absolute raw moment.</summary>
	[Pure]
	public T LogAbsoluteRawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.Zero;
			case 1: return T.Log(T.Abs(Mean));
		}

		if (IsStandard)
			return -T.Log(T.CreateChecked(order) + T.One);

		var mean = T.Abs(Mean);

		if (NumericUtils.AreEqual(mean, T.Zero))
			return LogCentralMoment(order);

		// Expand X = mean + Y, where Y is symmetric
		// and uniformly distributed on [-width/2, width/2].
		//
		// Only even central moments contribute.
		// After extracting the sign of mean^order,
		// every remaining term is nonnegative.

		var logMean = T.Log(mean);

		var result = T.NegativeInfinity;
		var logCoefficient = T.Zero;

		for (long k = 0; k <= order; k++)
		{
			if ((k & 1) == 0)
			{
				var logCentralMoment = k == 0
					? T.Zero
					: T.CreateChecked(k) * _logHalfWidth - T.Log(T.CreateChecked(k) + T.One);

				var term = logCoefficient + T.CreateChecked(order - k) * logMean + logCentralMoment;

				result = LogMath.LogAddExp(result, term);
			}

			if (k < order)
				logCoefficient += T.Log(T.CreateChecked(order) - T.CreateChecked(k)) - T.Log(T.CreateChecked(k) + T.One);
		}

		return result;
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => Moments.Variance,
			_ => T.Exp(LogCentralMoment(order))
		};
	}

	/// <summary>Calculates the natural logarithm of the central moment.</summary>
	[Pure]
	public T LogCentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		if ((order & 1) != 0)
			return T.NegativeInfinity;

		// E[(X - mean)^r] = (width / 2)^r / (r + 1).

		return T.CreateChecked(order) * _logHalfWidth - T.Log(T.CreateChecked(order) + T.One);
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => T.One,
			3 => T.Zero,
			4 => Numbers<T>.Nine / Numbers<T>.Five,
			_ => T.Exp(LogStandardizedMoment(order))
		};
	}

	/// <summary>Calculates the natural logarithm of the standardized moment.</summary>
	[Pure]
	public T LogStandardizedMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0 || order == 2)
			return T.Zero;

		if ((order & 1) != 0)
			return T.NegativeInfinity;

		// Standardized uniform distribution
		// has support [-sqrt(3), sqrt(3)].

		return Fractions<T>.Half * T.CreateChecked(order) * LogThree - T.Log(T.CreateChecked(order) + T.One);
	}

	#endregion

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		switch (order)
		{
			case 1: return Mean;
			case 2: return Moments.Variance;
		}

		if ((order & 1) != 0)
			return T.Zero;

		// Cumulants of order >= 2 are translation invariant
		// and homogeneous of degree equal to their order.

		return UniformCumulants<T>.CalculateScaled(order, T.CreateChecked(order) * _logWidth);
	}

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (NumericUtils.AreEqual(t, T.Zero))
			return T.Zero;

		if (T.IsPositiveInfinity(t))
			return NumericUtils.GreaterThan(Maximum, T.Zero) ? T.PositiveInfinity : T.NegativeInfinity;

		if (T.IsNegativeInfinity(t))
			return NumericUtils.LessThan(Minimum, T.Zero) ? T.PositiveInfinity : T.NegativeInfinity;
		
		// M(t) = exp(t * mean) * sinh(z) / z,
		// where z = t * width / 2.
		//
		// For larger arguments use an endpoint-based
		// representation to avoid overflow in sinh.

		var logSpan =
			T.Log(T.Abs(t)) + _logWidth;

		var span = T.Exp(logSpan);

		if (NumericUtils.LessThan(span, Fractions<T>.Eighth))
		{
			var z = span * Fractions<T>.Half;
			var squared = z * z;

			// log(sinh(z) / z) =
			// z²/6 - z⁴/180 + z⁶/2835
			// - z⁸/37800 + z¹⁰/467775 + ...

			var correction = squared *
				(
					T.One / Numbers<T>.Six + squared *
					(
						-T.One / T.CreateChecked(180) + squared *
						(
							T.One / T.CreateChecked(2835) + squared *
							(
								-T.One / T.CreateChecked(37800)
								+ squared / T.CreateChecked(467775)
							)
						)
					)
				);

			return t * Mean + correction;
		}

		var endpoint = NumericUtils.GreaterThan(t, T.Zero)
			? Maximum
			: Minimum;

		// M(t) =
		// exp(t * endpoint)
		// * (1 - exp(-abs(t) * width))
		// / (abs(t) * width).

		var logCorrection = NumericUtils.GreaterThan(span, T.CreateChecked(50))
			? T.Zero
			: T.Log(-T.ExpM1(-span));

		return t * endpoint + logCorrection - logSpan;
	}

	#endregion
}
