using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.Hypergeometric;

public static partial class HypergeometricFunctions
{
	#region Moments

	/// <summary>Calculates the mean of the distribution.</summary>
	[Pure]
	public static T Mean<T>(long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(population, successes, draws);
		return MeanCore<T>(population, successes, draws);
	}

	/// <summary>Calculates the univariate moment characteristics.</summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(population, successes, draws);

		var minimum = MinimumCore(population, successes, draws);
		var maximum = MaximumCore(successes, draws);

		if (minimum == maximum)
			return UnivariateMoments<T>.Degenerate(T.CreateChecked(minimum));

		var two = Numbers<T>.Two;
		var three = Numbers<T>.Three;
		var five = Numbers<T>.Five;
		var six = Numbers<T>.Six;

		var N = T.CreateChecked(population);
		var n = T.CreateChecked(draws);

		var p = T.CreateChecked(successes) / N;
		var q = T.CreateChecked(population - successes) / N;

		var f = n / N;
		var g = T.CreateChecked(population - draws) / N;

		var mean = n * p;
		var variance = mean * q * (T.CreateChecked(population - draws) / T.CreateChecked(population - 1));

		if (T.IsZero(variance))
			return new(mean, variance, T.NaN, T.NaN);

		if (population <= 3)
			return CalculateSmallPopulationMoments(population, successes, draws, mean, variance);

		var inversePopulation = T.One / N;
		var deviation = T.Sqrt(variance);

		var skewness = (q - p) * (g - f) / ((T.One - two * inversePopulation) * deviation);

		var pq = p * q;
		var fg = f * g;

		var numerator =
			(T.One - inversePopulation)
			* (T.One + inversePopulation - six * (pq + fg))
			+ six * pq * fg
			* (five - six * inversePopulation);

		var denominator =
			mean * q * g
			* (T.One - two * inversePopulation)
			* (T.One - three * inversePopulation);

		var excessKurtosis = numerator / denominator;

		return new(mean, variance, skewness, excessKurtosis);
	}

	private static UnivariateMoments<T> CalculateSmallPopulationMoments<T>(long population, long successes, long draws, T mean, T variance) where T : IFloatingPointIeee754<T>
	{
		var minimum = MinimumCore(population, successes, draws);
		var maximum = MaximumCore(successes, draws);

		var third = new CompensatedSum<T>();
		var fourth = new CompensatedSum<T>();

		for (var k = minimum; k <= maximum; k++)
		{
			var probability = T.Exp(LogProbabilityMassCore<T>(k, population, successes, draws));
			var delta = T.CreateChecked(k) - mean;
			var squared = delta * delta;

			third.Add(probability * squared * delta);
			fourth.Add(probability * squared * squared);
		}

		return MomentMath.FromCentralMoments(mean, variance, third.Value, fourth.Value);
	}

	#endregion

	#region Factorial Moments

	/// <summary>Calculates a falling factorial moment.</summary>
	[Pure]
	public static T FactorialMoment<T>(int order, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogFactorialMoment<T>(order, population, successes, draws));

	/// <summary>Calculates a logarithmic falling factorial moment.</summary>
	[Pure]
	public static T LogFactorialMoment<T>(int order, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(population, successes, draws);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		if (order > MaximumCore(successes, draws))
			return T.NegativeInfinity;

		var sum = new CompensatedSum<T>();

		for (var i = 0; i < order; i++)
		{
			sum.Add(
				T.Log(T.CreateChecked(draws - i))
				+ LogMath.LogRatio(T.CreateChecked(successes - i), T.CreateChecked(population - i)));
		}

		return sum.Value;
	}

	#endregion
}
