using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerical.Stability;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

public sealed partial class BetaFunctions<T> where T : IFloatingPointIeee754<T>
{
	private UnivariateMoments<T> CalculateMoments()
	{
		var p = Mean;
		var q = ComplementaryMean;
		var f = InverseConcentration;

		var pq = p * q;
		var difference = q - p;

		var variance = pq * f;
		var correction = T.One + f;

		var skewness = Numbers<T>.Two * difference * T.Sqrt(f) / (correction * T.Sqrt(p) * T.Sqrt(q));
		var excessKurtosis = Numbers<T>.Six * f * T.FusedMultiplyAdd(difference, difference, -pq * correction)
							 / (pq * correction * T.FusedMultiplyAdd(Numbers<T>.Two, f, T.One));

		return new UnivariateMoments<T>(p, variance, skewness, excessKurtosis);
	}

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return Mean;
		}

		var result = Mean;

		for (var i = 1; i < order; i++)
		{
			result *= RatioMath.FractionOfSum(Alpha + T.CreateChecked(i), Beta);

			if (result == T.Zero)
				break;
		}

		return result;
	}

	/// <summary>Calculates the natural logarithm of the raw moment.</summary>
	[Pure]
	public T LogRawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		return T.Min(T.Zero, LogBetaRatioFunction.Calculate(Alpha, Beta, T.CreateChecked(order)));
	}

	#endregion

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => Moments.Variance,
			_ => MomentMath.CentralMoment(StandardizedMoment(order), StandardDeviation, order)
		};
	}

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return T.One;
			case 3: return Moments.Skewness;
			case 4: return Moments.Kurtosis;
		}

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

		var previous = Moments.Skewness;
		var current = Moments.Kurtosis;

		var f = InverseConcentration;
		var asymmetry = (ComplementaryMean - Mean) / StandardDeviation;
		var coefficient = IsSymmetric ? T.Zero : f * asymmetry;

		for (long n = 5; n <= order; n++)
		{
			var value = T.CreateChecked(n);
			var k = value - T.One;

			var denominator = T.FusedMultiplyAdd(value - Numbers<T>.Two, f, T.One);
			var next = k / denominator * T.FusedMultiplyAdd(coefficient, current, previous);

			previous = current;
			current = next;
		}

		return current;
	}
}
