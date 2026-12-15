using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Polynomials;
using MathForge.Numerical.Summation;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions.Categorical;

/// <summary>
/// Provides moment and generating functions for the categorical
/// distribution with zero-based integer outcomes.
/// </summary>
public static class CategoricalFunctions
{
	#region Characteristics

	/// <summary>
	/// Calculates the univariate moment characteristics.
	/// </summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(ReadOnlySpan<T> probabilities) where T : IFloatingPointIeee754<T>
	{
		var mean = RawMoment(probabilities, 1);

		var second = new CompensatedSum<T>();
		var third = new CompensatedSum<T>();
		var fourth = new CompensatedSum<T>();

		for (var k = 0; k < probabilities.Length; k++)
		{
			var p = probabilities[k];

			if (T.IsZero(p))
				continue;

			var delta = T.CreateChecked(k) - mean;
			var square = delta * delta;
			var weighted = p * square;

			second.Add(weighted);
			third.Add(weighted * delta);
			fourth.Add(weighted * square);
		}

		return MomentMath.FromCentralMoments(mean, second.Value, third.Value, fourth.Value);
	}

	/// <summary>
	/// Calculates a raw moment of the specified order.
	/// </summary>
	[Pure]
	public static T RawMoment<T>(ReadOnlySpan<T> probabilities, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		var sum = new CompensatedSum<T>();

		if (order == 1)
		{
			for (var k = 1; k < probabilities.Length; k++)
				sum.Add(T.CreateChecked(k) * probabilities[k]);

			return sum.Value;
		}

		var exponent = T.CreateChecked(order);

		for (var k = 1; k < probabilities.Length; k++)
		{
			var p = probabilities[k];

			if (T.IsZero(p))
				continue;

			sum.Add(LogMath.Scale(p, exponent * T.Log(T.CreateChecked(k))));
		}

		return sum.Value;
	}

	#endregion

	#region Central Moments

	/// <summary>
	/// Calculates a central moment of the specified order.
	/// </summary>
	[Pure]
	public static T CentralMoment<T>(ReadOnlySpan<T> probabilities, T mean, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
		}

		var sum = new CompensatedSum<T>();
		var exponent = T.CreateChecked(order);
		var odd = (order & 1) != 0;

		for (var k = 0; k < probabilities.Length; k++)
		{
			var p = probabilities[k];

			if (T.IsZero(p))
				continue;

			var delta = T.CreateChecked(k) - mean;

			if (T.IsZero(delta))
				continue;

			var term = LogMath.Scale(
				p,
				exponent * T.Log(T.Abs(delta)));

			sum.Add(odd && delta < T.Zero ? -term : term);
		}

		return sum.Value;
	}

	#endregion
	
	/// <summary>
	/// Calculates a falling factorial moment of the specified order.
	/// </summary>
	[Pure]
	public static T FactorialMoment<T>(ReadOnlySpan<T> probabilities, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (order >= probabilities.Length)
			return T.Zero;

		if (order == 1)
			return RawMoment(probabilities, 1);

		var sum = new CompensatedSum<T>();
		var logFactorial = T.Zero;

		// Initial falling factorial: (r)_r = r!
		for (var j = 2; j <= order; j++)
			logFactorial += T.Log(T.CreateChecked(j));

		for (var k = order; k < probabilities.Length; k++)
		{
			if (k > order) 
				logFactorial += T.LogP1(T.CreateChecked(order) / T.CreateChecked(k - order));

			var p = probabilities[k];

			if (!T.IsZero(p))
				sum.Add(LogMath.Scale(p, logFactorial));
		}

		return sum.Value;
	}
	
	/// <summary>
	/// Calculates the probability generating function.
	/// </summary>
	[Pure]
	public static T ProbabilityGeneratingFunction<T>(ReadOnlySpan<T> probabilities, T z) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotProbability(z);

		if (probabilities.IsEmpty)
			throw new ArgumentException("The probability span must not be empty.", nameof(probabilities));

		if (T.IsZero(z))
			return probabilities[0];

		if (z == T.One)
			return T.One;

		return HornerPolynomial.Evaluate<T, T>(probabilities, z);
	}
}