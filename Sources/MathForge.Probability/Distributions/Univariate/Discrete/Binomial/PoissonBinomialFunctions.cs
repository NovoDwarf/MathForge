using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>
/// Provides generating and moment functions for the
/// Poisson binomial distribution.
/// </summary>
public static class PoissonBinomialFunctions
{
	/// <summary>
	/// Calculates the univariate moment characteristics.
	/// </summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(ReadOnlySpan<T> probabilities) where T : IFloatingPointIeee754<T>
	{
		var (mean, variance, third, fourth) = CalculateCumulants(probabilities);
		return MomentMath.FromCumulants(mean, variance, third, fourth);
	}

	#region Factorial Moments

	/// <summary>
	/// Calculates the falling factorial moment of the specified order.
	/// </summary>
	[Pure]
	public static T FactorialMoment<T>(ReadOnlySpan<T> probabilities, int order) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogFactorialMoment(probabilities, order));

	/// <summary>
	/// Calculates the natural logarithm of a falling factorial moment.
	/// </summary>
	[Pure]
	public static T LogFactorialMoment<T>(ReadOnlySpan<T> probabilities, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(order);

		ValidateProbabilities(probabilities);

		if (order == 0)
			return T.Zero;

		if (order > probabilities.Length)
			return T.NegativeInfinity;

		var moments = new T[checked(order + 1)];
		var logarithms = new T[moments.Length];

		Array.Fill(moments, T.NegativeInfinity);

		moments[0] = T.Zero;

		for (var r = 1; r <= order; r++)
			logarithms[r] = T.Log(T.CreateChecked(r));

		var processed = 0;

		foreach (var p in probabilities)
		{
			if (T.IsZero(p))
				continue;

			processed++;

			var logP = T.Log(p);
			var maximum = Math.Min(processed, order);

			for (var r = maximum; r >= 1; r--)
				moments[r] = LogMath.LogAddExp(moments[r], logarithms[r] + logP + moments[r - 1]);
		}

		return moments[order];
	}

	#endregion

	#region Cumulants

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public static T Cumulant<T>(ReadOnlySpan<T> probabilities, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		var sum = new CompensatedSum<T>();

		foreach (var p in probabilities)
			sum.Add(BernoulliCumulants.Calculate(p, order));

		return sum.Value;
	}

	/// <summary>Accumulates the first four cumulants in a single pass over the trials.</summary>
	[Pure]
	internal static (T First, T Second, T Third, T Fourth) CalculateCumulants<T>(ReadOnlySpan<T> probabilities)
		where T : IFloatingPointIeee754<T>
	{
		var first = new CompensatedSum<T>();
		var second = new CompensatedSum<T>();
		var third = new CompensatedSum<T>();
		var fourth = new CompensatedSum<T>();

		foreach (var p in probabilities)
		{
			MathGuard.ThrowIfNotProbability(p);

			var cumulants = BernoulliCumulants.CalculateFirstFourCore(p);

			first.Add(cumulants.First);
			second.Add(cumulants.Second);
			third.Add(cumulants.Third);
			fourth.Add(cumulants.Fourth);
		}

		return (first.Value, second.Value, third.Value, fourth.Value);
	}

	#endregion

	#region Generating Functions

	/// <summary>
	/// Calculates the probability generating function.
	/// </summary>
	[Pure]
	public static T ProbabilityGeneratingFunction<T>(ReadOnlySpan<T> probabilities, T z) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityGeneratingFunction(probabilities, z));

	/// <summary>
	/// Calculates the logarithmic probability generating function.
	/// </summary>
	[Pure]
	public static T LogProbabilityGeneratingFunction<T>(ReadOnlySpan<T> probabilities, T z) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotProbability(z);
		ValidateProbabilities(probabilities);

		if (NumericUtils.AreEqual(z, T.One))
			return T.Zero;

		var sum = new CompensatedSum<T>();

		var logZ = T.Log(z);
		var complement = T.One - z;

		foreach (var p in probabilities)
		{
			if (NumericUtils.AreEqual(p, T.Zero))
				continue;

			if (NumericUtils.AreEqual(p, T.One))
			{
				if (NumericUtils.AreEqual(z, T.Zero))
					return T.NegativeInfinity;

				sum.Add(logZ);
				continue;
			}

			if (NumericUtils.GreaterThanOrEqual(z, Fractions<T>.Half))
			{
				sum.Add(T.LogP1(-p * complement));
				continue;
			}

			sum.Add(LogMath.LogAddExp(
			T.LogP1(-p), T.Log(p) + logZ));
		}

		return sum.Value;
	}

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public static T MomentGeneratingFunction<T>(ReadOnlySpan<T> probabilities, T t) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogMomentGeneratingFunction(probabilities, t));

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public static T LogMomentGeneratingFunction<T>(ReadOnlySpan<T> probabilities, T t) where T : IFloatingPointIeee754<T>
	{
		ValidateProbabilities(probabilities);

		if (T.IsNaN(t))
			return T.NaN;

		if (NumericUtils.AreEqual(t, T.Zero))
			return T.Zero;

		var sum = new CompensatedSum<T>();

		var nearZero = NumericUtils.LessThanOrEqual(T.Abs(t), Fractions<T>.Half);

		var exponential = nearZero
			? T.ExpM1(t)
			: T.Zero;

		foreach (var p in probabilities)
		{
			if (NumericUtils.AreEqual(p, T.Zero))
				continue;

			if (NumericUtils.AreEqual(p, T.One))
			{
				if (T.IsInfinity(t))
					return t;

				sum.Add(t);
				continue;
			}

			if (T.IsPositiveInfinity(t))
				return T.PositiveInfinity;

			if (nearZero)
			{
				sum.Add(T.LogP1(p * exponential));
				continue;
			}

			sum.Add(LogMath.LogAddExp(T.LogP1(-p), T.Log(p) + t));
		}

		return sum.Value;
	}

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public static T CumulantGeneratingFunction<T>(
		ReadOnlySpan<T> probabilities, T t)
		where T : IFloatingPointIeee754<T>
		=> LogMomentGeneratingFunction(probabilities, t);

	#endregion

	private static void ValidateProbabilities<T>(ReadOnlySpan<T> probabilities) where T : IFloatingPointIeee754<T>
	{
		foreach (var p in probabilities)
			MathGuard.ThrowIfNotProbability(p);
	}
}
