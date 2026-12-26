using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

public sealed partial class TruncatedNormalFunctions<T> where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	#region Moments

	private UnivariateMoments<T> CalculateMoments()
	{
		var mean = IsSymmetric
			? Location
			: T.Clamp(Destandardize(StandardMoments.Mean), Minimum, Maximum);

		var variance = StandardDeviation * StandardDeviation;
		var skewness = IsSymmetric
			? T.Zero
			: StandardMoments.Skewness;

		return new(mean, variance, skewness, StandardMoments.ExcessKurtosis);
	}

	private static T ScaleMoment(T moment, T logScale)
	{
		if (NumericUtils.AreEqual(moment, T.Zero))
			return moment;

		return T.CopySign(T.Exp(T.Log(T.Abs(moment)) + logScale), moment);
	}

	#endregion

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

		if (IsUntruncated)
			return NormalMomentFunctions.RawMoment(Location, Scale, order);

		if (IsStandard)
			return _functions.RawMoment(order);

		if (NumericUtils.AreEqual(Mean, T.Zero))
			return CentralMoment(order);

		var scale = T.Max(T.Abs(Mean), StandardDeviation);

		var normalizedMean = Mean / scale;
		var normalizedDeviation = StandardDeviation / scale;

		var result = T.Zero;
		var coefficient = T.One;

		for (long k = 0; k <= order; k++)
		{
			var moment = k switch
			{
				0 => T.One,
				1 => T.Zero,
				_ => StandardizedMoment((int)k)
			};

			if (!NumericUtils.AreEqual(moment, T.Zero))
				result += coefficient * IntegerPower.Calculate(normalizedMean, order - (int)k) * IntegerPower.Calculate(normalizedDeviation, (int)k) * moment;
			
			coefficient *= (T.CreateChecked(order) - T.CreateChecked(k)) / (T.CreateChecked(k) + T.One);
		}

		return ScaleMoment(result, T.CreateChecked(order) * T.Log(scale));
	}

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return Moments.Variance;
		}

		if (IsUntruncated)
			return NormalMomentFunctions.CentralMoment(Scale, order);

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

		return ScaleMoment(_functions.StandardizedMoment(order), T.CreateChecked(order) * T.Log(StandardDeviation));
	}

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> _functions.StandardizedMoment(order);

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

		if (IsUntruncated)
			return T.Zero;

		return ScaleMoment(_functions.Cumulant(order), T.CreateChecked(order) * _logScale);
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

		if (IsUntruncated)
			return NormalMomentFunctions.LogMomentGeneratingFunction(Location, Scale, t);

		if (T.IsPositiveInfinity(t))
			return NumericUtils.GreaterThan(Maximum, T.Zero) ? T.PositiveInfinity : T.NegativeInfinity;

		if (T.IsNegativeInfinity(t))
			return NumericUtils.LessThan(Minimum, T.Zero) ? T.PositiveInfinity : T.NegativeInfinity;

		var scaled = t * StandardDeviation;

		if (!(NumericUtils.LessThan(T.Abs(scaled), StandardTruncatedNormalFunctions<T>.Constants.GeneratingFunctionThreshold)))
			return t * Location + _functions.LogMomentGeneratingFunction(t * Scale);

		var squared = scaled * scaled;

		return t * Mean
			   + squared * Fractions<T>.Half
			   + Moments.Skewness * squared * scaled / Numbers<T>.Six
			   + Moments.ExcessKurtosis * squared * squared / T.CreateChecked(24);
	}

	#endregion
}
