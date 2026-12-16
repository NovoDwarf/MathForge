using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType;

/// <summary>
/// Provides numerical functions for phase-type distributions.
/// </summary>
public static class PhaseTypeFunctions
{
	/// <summary>
	/// The number of additional terms used in the uniformization series.
	/// </summary>
	private const int AdditionalTerms = 64;

	/// <summary>
	/// Calculates the logarithmic state probabilities of a sequential
	/// phase-type process, including its absorbing state.
	/// </summary>
	[Pure]
	public static T[] SequentialLogProbabilities<T>(ReadOnlySpan<T> rates, T time) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(time);
		MathArgumentException.ThrowIfNegative(time);

		var maximumRate = ValidateRates(rates);
		var size = checked(rates.Length + 1);

		if (T.IsZero(time))
			return CreateInitialState<T>(size);

		var logMu = T.Log(maximumRate) + T.Log(time);
		var squarings = int.CreateChecked(T.Max(T.Zero, T.Ceiling(logMu / Logs<T>.NaturalTwo)));
		var logScaledMu = logMu - T.CreateChecked(squarings) * Logs<T>.NaturalTwo;
		var scaledMu = T.Exp(logScaledMu);

		var logStay = new T[size];
		var logAdvance = new T[size];

		InitializeTransitions(rates, maximumRate, logStay, logAdvance);

		var length = checked(size * size);

		var transition = new T[length];
		var power = new T[length];
		var buffer = new T[length];

		LogMatrix.SetZero<T>(transition);
		LogMatrix.SetIdentity<T>(power, size);

		var logWeight = -scaledMu;

		// Initial Poisson term (k = 0).
		for (var i = 0; i < size; i++)
			transition[i * size + i] = logWeight;

		var terms = checked(rates.Length + AdditionalTerms);

		for (var k = 1; k <= terms; k++)
		{
			MultiplyBySequentialTransition<T>(power, logStay, logAdvance, buffer, size);

			(power, buffer) = (buffer, power);

			logWeight += logScaledMu - T.Log(T.CreateChecked(k));

			LogMatrix.AddScaledUpperTriangular<T>(transition, power, logWeight, size);
		}

		LogMatrix.NormalizeUpperTriangularRows<T>(transition, size);

		for (var i = 0; i < squarings; i++)
		{
			LogMatrix.MultiplyUpperTriangular<T>(transition, transition, buffer, size);

			(transition, buffer) = (buffer, transition);

			LogMatrix.NormalizeUpperTriangularRows<T>(transition, size);
		}

		return transition.AsSpan(0, size).ToArray();
	}

	#region Numerical Helpers

	private static void InitializeTransitions<T>(ReadOnlySpan<T> rates, T maximumRate, Span<T> logStay, Span<T> logAdvance) where T : IFloatingPointIeee754<T>
	{
		for (var i = 0; i < rates.Length; i++)
		{
			var logRatio = T.Min(T.Zero, LogMath.LogRatio(rates[i], maximumRate));

			logAdvance[i] = logRatio;
			logStay[i] = LogMath.LogOneMinusExp(logRatio);
		}

		// Absorbing state.
		logStay[^1] = T.Zero;
		logAdvance[^1] = T.NegativeInfinity;
	}

	private static void MultiplyBySequentialTransition<T>(ReadOnlySpan<T> matrix, ReadOnlySpan<T> logStay, ReadOnlySpan<T> logAdvance, Span<T> destination, int size) where T : IFloatingPointIeee754<T>
	{
		for (var i = 0; i < size; i++)
		{
			var row = i * size;

			for (var j = i; j < size; j++)
			{
				var stay = matrix[row + j] + logStay[j];
				var advance = j > i
					? matrix[row + j - 1] + logAdvance[j - 1]
					: T.NegativeInfinity;

				destination[row + j] = LogMath.LogAddExp(stay, advance);
			}
		}
	}

	private static T[] CreateInitialState<T>(int size) where T : IFloatingPointIeee754<T>
	{
		var result = new T[size];

		Array.Fill(result, T.NegativeInfinity);

		result[0] = T.Zero;

		return result;
	}

	#endregion

	private static T ValidateRates<T>(ReadOnlySpan<T> rates) where T : IFloatingPointIeee754<T>
	{
		if (rates.IsEmpty)
			throw new ArgumentException("At least one stage is required.", nameof(rates));

		var maximum = T.Zero;

		foreach (var rate in rates)
		{
			MathArgumentException.ThrowIfNotFinite(rate, nameof(rates));
			MathArgumentException.ThrowIfNegativeOrZero(rate, nameof(rates));

			maximum = T.Max(maximum, rate);
		}

		return maximum;
	}
}
