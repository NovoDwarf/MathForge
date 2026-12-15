using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Functions.Binomial;

/// <summary>
/// Provides cumulant functions for the Bernoulli distribution.
/// </summary>
public static class BernoulliCumulants
{
	/// <summary>
	/// Calculates the cumulant of the specified order.
	/// </summary>
	[Pure]
	public static T Calculate<T>(T probability, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotProbability(probability);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

		if (order == 1)
			return probability;

		if (T.IsZero(probability) || probability == T.One)
			return T.Zero;

		var p = probability;
		var q = T.One - p;
		var pq = p * q;

		switch (order)
		{
			case 2: return pq;
			case 3: return pq * (q - p);
			case 4: return pq * T.FusedMultiplyAdd(-Numbers<T>.Six, pq, T.One);
		}

		var odd = (order & 1) != 0;

		if (p == Fractions<T>.Half && odd)
			return T.Zero;

		var reflected = p > Fractions<T>.Half;

		if (reflected)
			p = q;

		var coefficients = GetCoefficients(order);
		var result = T.Zero;

		for (var k = coefficients.Length - 1; k >= 1; k--)
			result = T.FusedMultiplyAdd(result, p, T.CreateSaturating(coefficients[k]));
		
		result *= p;

		return reflected && odd ? -result : result;
	}

	/// <summary>
	/// Calculates the first four cumulants.
	/// </summary>
	[Pure]
	public static (T First, T Second, T Third, T Fourth) CalculateFirstFour<T>(T probability) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotProbability(probability);

		return CalculateFirstFourCore(probability);
	}

	[Pure]
	internal static (T First, T Second, T Third, T Fourth) CalculateFirstFourCore<T>(T p) where T : IFloatingPointIeee754<T>
	{
		var q = T.One - p;
		var pq = p * q;

		return (
			p,
			pq,
			pq * (q - p),
			pq * T.FusedMultiplyAdd(
				-Numbers<T>.Six, pq, T.One));
	}

	/// <summary>
	/// Calculates the integer coefficients of the cumulant polynomial.
	/// </summary>
	[Pure]
	public static BigInteger[] GetCoefficients(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

		var coefficients = new BigInteger[checked(order + 1)];

		coefficients[1] = BigInteger.One;

		for (var n = 1; n < order; n++)
		for (var k = n + 1; k >= 1; k--)
			coefficients[k] = k * coefficients[k] - (k - 1) * coefficients[k - 1];

		return coefficients;
	}
}